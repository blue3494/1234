using System;
using System.Windows.Forms;

namespace KartRider;

internal static class Program
{
	public static Launcher LauncherDlg;

	public static bool PreventItem;

	public static bool Developer_Name;

	public static ushort Version;

	public static string DataTime;

	static Program()
	{
		Developer_Name = true;
		Version = 236;
		DataTime = "2A 97 00 00";
	}

	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(LauncherDlg = new Launcher());
	}
}
