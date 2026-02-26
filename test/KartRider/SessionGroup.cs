using System.Net.Sockets;

namespace KartRider;

public class SessionGroup
{
	public object m_lock = new object();

	public int TimeAttackStartTicks;

	public int SendPlaneCount = 6;

	public int TotalSendPlaneCount = 6;

	public byte PlaneCheck1;

	public static uint LucciMax = 9999999u;

	public static ushort usLocale = 1002;

	public static byte nClientLoc = 118;

	public static string Service = "kr";

	public static string Developer = "KartRider 2023 by LAON";

	public ClientSession Client { get; set; }

	public SessionGroup(Socket clientSocket, Socket serverSocket)
	{
		Client = new ClientSession(this, clientSocket);
	}
}
