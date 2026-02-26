using System;
using System.Net;
using System.Net.Sockets;

namespace KartRider;

public class RouterListener
{
	public static string sIP;

	public static string forceConnect;

	public static IPEndPoint CurrentUDPServer { get; set; }

	public static string ForceConnect { get; set; }

	public static TcpListener Listener { get; private set; }

	public static SessionGroup MySession { get; set; }

	static RouterListener()
	{
		sIP = "127.0.0.1";
	}

	public static void OnAcceptSocket(IAsyncResult ar)
	{
		try
		{
			new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			Socket clientSocket = Listener.EndAcceptSocket(ar);
			forceConnect = sIP;
			if (!(ForceConnect == "") && ForceConnect != "0.0.0.0")
			{
				forceConnect = ForceConnect;
			}
			MySession = new SessionGroup(clientSocket, null);
			GameSupport.PcFirstMessage();
		}
		catch
		{
		}
		Listener.BeginAcceptSocket(OnAcceptSocket, null);
	}

	public static void Start()
	{
		Console.WriteLine("Load server IP : {0}:39312", sIP);
		ForceConnect = "";
		Listener = new TcpListener(IPAddress.Parse("127.0.0.1"), 39312);
		Listener.Start();
		Listener.BeginAcceptSocket(OnAcceptSocket, null);
		CurrentUDPServer = new IPEndPoint(IPAddress.Parse(sIP), 39311);
	}
}
