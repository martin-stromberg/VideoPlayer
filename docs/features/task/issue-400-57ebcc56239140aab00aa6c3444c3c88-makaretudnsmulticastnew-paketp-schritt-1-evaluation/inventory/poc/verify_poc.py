"""Isolated API PoC, not product acceptance. Python 3.13 + zeroconf 0.154.1."""
import sys, pathlib, subprocess, socket, struct, time, threading, uuid, json
from zeroconf import Zeroconf, IPVersion
from zeroconf._protocol.incoming import DNSIncoming
poc=pathlib.Path(__file__).resolve().parent
lan=sys.argv[1]
results=[]
for framework in ['net11.0','net10.0']:
    for package in ['haukcode','makaretu']:
        name='Issue400Poc-'+uuid.uuid4().hex[:8]
        stype='_videowebplayer._tcp.local.'; full=name+'.'+stype
        records=[]; active=True
        sock=socket.socket(socket.AF_INET,socket.SOCK_DGRAM,socket.IPPROTO_UDP)
        sock.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1);sock.bind(('',5353))
        sock.setsockopt(socket.IPPROTO_IP,socket.IP_ADD_MEMBERSHIP,socket.inet_aton('224.0.0.251')+socket.inet_aton(lan))
        sock.setsockopt(socket.IPPROTO_IP,socket.IP_MULTICAST_IF,socket.inet_aton(lan));sock.settimeout(.2)
        def capture():
            while active:
                try:
                    data,source=sock.recvfrom(65535);msg=DNSIncoming(data)
                    if msg.valid and msg.is_response():
                        for rr in msg.answers():
                            if name.lower() in str(rr).lower():
                                records.append(dict(name=rr.name,type=rr.type,ttl=rr.ttl,source=source[0]))
                except socket.timeout:pass
        thread=threading.Thread(target=capture);thread.start()
        p=None
        try:
            p=subprocess.Popen(['dotnet',str(poc/'bin'/'Release'/framework/'MdnsApiPoc.dll'),package,name],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE,text=True)
            started=json.loads(p.stdout.readline());time.sleep(5)
            z=Zeroconf(interfaces=[lan],ip_version=IPVersion.V4Only)
            info=z.get_service_info(stype,full,timeout=8000);z.close()
            assert info and info.port==18401 and info.server==started['host']+'.local.'
            assert info.properties[b'path']==b'/' and info.properties[b'app']==b'VideoWebPlayer'
            assert info.parsed_addresses()
            # Explicit queries after ready, separate from announcement-based resolution.
            before=len(records)
            for domain,qtype in [(stype,12),(full,33),(full,16)]:
                encoded=b''.join(bytes([len(part)])+part.encode() for part in domain.rstrip('.').split('.'))+b'\0'
                sock.sendto(struct.pack('!HHHHHH',0,0,1,0,0,0)+encoded+struct.pack('!HH',qtype,1),('224.0.0.251',5353));time.sleep(1.2)
            positive=sorted(set(r['type'] for r in records[before:] if r['ttl']>0))
            assert {12,16,33}.issubset(positive),positive
            before_stop=len(records);p.stdin.write('stop\n');p.stdin.flush();p.wait(timeout=10);time.sleep(1)
            goodbye=sorted(set(r['type'] for r in records[before_stop:] if r['ttl']==0))
            assert 12 in goodbye
            before_negative=len(records)
            for attempt in range(3):
                for domain,qtype in [(stype,12),(full,33),(full,16)]:
                    encoded=b''.join(bytes([len(part)])+part.encode() for part in domain.rstrip('.').split('.'))+b'\0'
                    sock.sendto(struct.pack('!HHHHHH',0,0,1,0,0,0)+encoded+struct.pack('!HH',qtype,1),('224.0.0.251',5353))
                time.sleep(2)
            negative=sum(r['ttl']>0 for r in records[before_negative:]);assert negative==0
            row=dict(framework=framework,package=package,runtime=started['runtime'],instance=name,profile='matched',positive_query_types=positive,goodbye_ttl0_types=goodbye,post_exit_query_seconds=6,post_exit_positive_records=negative,exit=p.returncode)
            results.append(row);print(json.dumps(row),flush=True)
        finally:
            if p and p.poll() is None:p.kill();p.wait()
            active=False;thread.join();sock.close()
(poc/'results.json').write_text(json.dumps(dict(date='2026-12-27',browser='Python 3.13.14 / zeroconf 0.154.1',network='Windows Ethernet IPv4',runs=results),indent=2),encoding='utf8')
