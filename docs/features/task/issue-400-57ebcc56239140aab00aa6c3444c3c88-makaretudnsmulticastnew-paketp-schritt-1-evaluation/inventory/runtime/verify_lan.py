"""Independent IPv4 LAN verification of the unchanged VideoWebPlayer server.
Uses zeroconf for DNS-SD and a separate multicast socket for actual record TTLs.
Runtime database, credentials and logs are isolated in artifacts/400-lan-instance.
"""
import uuid,base64,os,sys,time,json,socket,struct,threading,subprocess,signal,pathlib,urllib.request,secrets
from zeroconf import Zeroconf,ServiceBrowser,IPVersion
from zeroconf._protocol.incoming import DNSIncoming

root=pathlib.Path.cwd(); out=pathlib.Path(__file__).resolve().parent
runid=uuid.uuid4().hex[:8];instance=root/'artifacts'/'400-lan-instance'/runid;instance.mkdir(parents=True,exist_ok=True)
lan=sys.argv[1]; name='Issue400Runtime-'+runid; stype='_videowebplayer._tcp.local.'; full=name+'.'+stype
start=time.monotonic(); phase='initial'; events=[]; records=[]
f=open(out/'lan-events.jsonl','w',encoding='utf8')
def emit(kind,**data):
    row=dict(t=round(time.monotonic()-start,3),phase=phase,kind=kind,**data);events.append(row);f.write(json.dumps(row,default=str)+'\n');f.flush();print(json.dumps(row,default=str),flush=True)
sock=socket.socket(socket.AF_INET,socket.SOCK_DGRAM,socket.IPPROTO_UDP);sock.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1);sock.bind(('',5353));sock.setsockopt(socket.IPPROTO_IP,socket.IP_ADD_MEMBERSHIP,socket.inet_aton('224.0.0.251')+socket.inet_aton(lan));sock.settimeout(1);sock.setsockopt(socket.IPPROTO_IP,socket.IP_MULTICAST_IF,socket.inet_aton(lan))
running=True
def capture():
    while running:
        try:
            data,addr=sock.recvfrom(65535);incoming=DNSIncoming(data)
            if not incoming.valid or not incoming.is_response():continue
            for rr in incoming.answers():
                if 'issue400runtime' in str(rr).lower():
                    row=dict(source=addr[0],name=rr.name,type=rr.type,ttl=rr.ttl,record=str(rr));records.append((phase,row));emit('wire_record',**row)
        except socket.timeout:pass
        except Exception as e:
            if running:emit('capture_error',error=str(e))
threading.Thread(target=capture,daemon=True).start()
class Listener:
    def add_service(self,z,t,n):emit('browser_add',name=n)
    def update_service(self,z,t,n):emit('browser_update',name=n)
    def remove_service(self,z,t,n):emit('browser_remove',name=n)
z=Zeroconf(interfaces=[lan],ip_version=IPVersion.V4Only);browser=ServiceBrowser(z,stype,Listener())
env=os.environ.copy();env.update({'ASPNETCORE_ENVIRONMENT':'Production','DOTNET_ENVIRONMENT':'Production','Kestrel__Endpoints__Http__Url':'http://0.0.0.0:18400','ASPNETCORE_URLS':'http://0.0.0.0:18400','ConnectionStrings__DefaultConnection':'Data Source='+str(instance/'runtime.db'),'Mdns__InstanceName':name,'Mdns__Port':'18400','Mdns__Enabled':'true','Jwt__Key':base64.b64encode(secrets.token_bytes(32)).decode(),'Jwt__ApiToken':secrets.token_urlsafe(32),'Jwt__ApiToken__Maui':secrets.token_urlsafe(32),'Jwt__ApiToken__Web':secrets.token_urlsafe(32),'AutoUpdate__Enabled':'false','AutoUpdate__HostedServicesEnabled':'false','AutoUpdate__EnableAutomaticDownload':'false','AutoUpdate__EnableAutomaticInstallation':'false','Serilog__MinimumLevel__Default':'Information','Backups__Path':str(instance/'Backups')})
server=None

def launch(enabled):
    env['Mdns__Enabled']=str(enabled).lower(); log=open(out/('server-enabled.log' if enabled else 'server-disabled.log'),'w',encoding='utf8')
    p=subprocess.Popen(['dotnet',str(root/'artifacts/bin/400-lan-publish/VideoWebPlayer.dll'),'--contentRoot',str(root/'artifacts/bin/400-lan-publish')],cwd=instance,env=env,stdout=log,stderr=subprocess.STDOUT,creationflags=subprocess.CREATE_NEW_PROCESS_GROUP)
    emit('server_start',pid=p.pid,operator_enabled=enabled,environment='Production',port=18400)
    for _ in range(90):
        if p.poll() is not None:raise RuntimeError('server exited '+str(p.returncode))
        try:urllib.request.urlopen('http://127.0.0.1:18400/Account/Login',timeout=2);return p
        except Exception:time.sleep(1)
    raise RuntimeError('server startup timeout')
def resolve():
    info=z.get_service_info(stype,full,timeout=10000)
    emit('resolve',found=info is not None,server=info.server if info else None,port=info.port if info else None,properties={k.decode():v.decode() for k,v in info.properties.items()} if info else None,addresses=info.parsed_addresses() if info else None)
    return info
def query_wire(label):
    before=len(records)
    for attempt in range(3):
        for domain,qtype in [(stype,12),(full,33),(full,16)]:
            encoded=b''.join(bytes([len(part)])+part.encode() for part in domain.rstrip('.').split('.'))+b'\0'
            packet=struct.pack('!HHHHHH',0,0,1,0,0,0)+encoded+struct.pack('!HH',qtype,1)
            emit('explicit_query',label=label,attempt=attempt+1,name=domain,type=qtype)
            sock.sendto(packet,('224.0.0.251',5353))
        time.sleep(2)
    positive=[r for p,r in records[before:] if r['ttl']>0]
    emit('explicit_query_result',label=label,seconds=6,positive_records=len(positive),types=sorted(set(r['type'] for r in positive)))
    return positive
try:
    server=launch(True);time.sleep(5);info=resolve()
    assert info and info.port==18400 and info.server.endswith('.local.') and info.properties[b'path']==b'/' and info.properties[b'app']==b'VideoWebPlayer'
    query_wire('enabled')
    ui_log=open(out/'admin-ui.log','w',encoding='utf8')
    helper=list((root/'artifacts/400-ui-build/bin').rglob('AdminUi.dll'))[0]
    ui=subprocess.Popen(['dotnet',str(helper),'http://127.0.0.1:18400'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=ui_log,text=True)
    def ui_expect(expected):
        received=ui.stdout.readline().strip()
        emit('admin_ui',expected=expected,received=received)
        if received != expected:raise RuntimeError('Admin UI helper failed; inspect admin-ui.log')
    ui_expect('ready')
    phase='admin_off';ui.stdin.write('off\n');ui.stdin.flush();ui_expect('off');emit('admin_saved',enabled=False,pid=server.pid);time.sleep(70)
    z2=Zeroconf(interfaces=[lan],ip_version=IPVersion.V4Only);gone=z2.get_service_info(stype,full,timeout=6000);emit('fresh_query_off',found=gone is not None);z2.close()
    query_wire('admin_off')
    phase='admin_on';ui.stdin.write('on\n');ui.stdin.flush();ui_expect('on');emit('admin_saved',enabled=True,pid=server.pid);time.sleep(70);assert resolve();query_wire('admin_on');ui.stdin.write('quit\n');ui.stdin.flush();ui.wait(timeout=20)
    phase='shutdown';emit('shutdown_signal',pid=server.pid,signal='CTRL_BREAK_EVENT');server.send_signal(signal.CTRL_BREAK_EVENT);server.wait(timeout=25);emit('server_exit',code=server.returncode);time.sleep(5)
    query_wire('shutdown');z4=Zeroconf(interfaces=[lan],ip_version=IPVersion.V4Only);emit('fresh_query_shutdown',found=z4.get_service_info(stype,full,timeout=6000) is not None);z4.close()
    phase='operator_off';server=launch(False);time.sleep(10);z3=Zeroconf(interfaces=[lan],ip_version=IPVersion.V4Only);negative=z3.get_service_info(stype,full,timeout=6000);emit('operator_off_query',found=negative is not None);z3.close();query_wire('operator_off')
    emit('result',status='completed',admin_goodbye_ttl0=any(p=='admin_off' and r['ttl']==0 for p,r in records),shutdown_goodbye_ttl0=any(p=='shutdown' and r['ttl']==0 for p,r in records))
except Exception as e:
    emit('failure',error=repr(e));raise
finally:
    if server and server.poll() is None:
        try:server.send_signal(signal.CTRL_BREAK_EVENT);server.wait(timeout=20)
        except Exception:server.kill();emit('cleanup_forced_kill',pid=server.pid)
    running=False;browser.cancel();z.close();sock.close();f.close()







