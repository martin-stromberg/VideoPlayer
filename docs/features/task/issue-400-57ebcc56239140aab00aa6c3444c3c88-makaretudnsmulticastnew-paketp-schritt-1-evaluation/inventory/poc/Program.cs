using System.Net;
using System.Text.Json;

var package = args[0];
var instance = args[1];
var host = Dns.GetHostName();
const ushort port = 18401;
IDisposable advertiser;
Makaretu.Dns.ServiceDiscovery? discovery = null;
Makaretu.Dns.ServiceProfile? makaretuProfile = null;
if (package == "haukcode")
{
    var profile = new Haukcode.Mdns.ServiceProfile(instance, "_videowebplayer._tcp", port,
        new Dictionary<string, string> { ["path"] = "/", ["app"] = "VideoWebPlayer" }, host);
    if (profile.FullServiceType != "_videowebplayer._tcp.local." || profile.Hostname != host + ".local.")
        throw new InvalidOperationException("Profile differs from expected host/type");
    var haukcode = new Haukcode.Mdns.MdnsAdvertiser(profile);
    haukcode.Start();
    advertiser = haukcode;
}
else
{
    discovery = new Makaretu.Dns.ServiceDiscovery();
    makaretuProfile = new Makaretu.Dns.ServiceProfile(new Makaretu.Dns.DomainName(instance),
        new Makaretu.Dns.DomainName("_videowebplayer._tcp"), port)
    { HostName = new Makaretu.Dns.DomainName(host + ".local") };
    makaretuProfile.AddProperty("path", "/");
    makaretuProfile.AddProperty("app", "VideoWebPlayer");
    discovery.Advertise(makaretuProfile);
    discovery.Announce(makaretuProfile);
    advertiser = discovery;
}
Console.WriteLine(JsonSerializer.Serialize(new { state = "started", package, instance, host, port,
    runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription }));
Console.ReadLine();
if (discovery is not null) discovery.Unadvertise(makaretuProfile!);
advertiser.Dispose();
Console.WriteLine("stopped");
