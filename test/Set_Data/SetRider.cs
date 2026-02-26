using System.IO;

namespace Set_Data;

public static class SetRider
{
	public static string UserID = "WIZONE";

	public static uint UserNO = 201810291u;

	public static string Nickname = "카트라이더";

	public static string RiderIntro = "";

	public static uint Lucci = 1000000u;

	public static int RP = 10000000;

	public static short SlotChanger = 30000;

	public static uint pmap = 0u;

	public static void Save_SetRider()
	{
		using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Nickname + FileName.Extension, append: false))
		{
			streamWriter.Write(Nickname);
		}
		using StreamWriter streamWriter2 = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_SlotChanger + FileName.Extension, append: false);
		streamWriter2.Write(SlotChanger);
	}

	public static void Load_SetRider()
	{
		string path = FileName.SetRider_LoadFile + FileName.SetRider_Nickname + FileName.Extension;
		if (File.Exists(path))
		{
			Nickname = File.ReadAllText(path);
		}
		else
		{
			using StreamWriter streamWriter = new StreamWriter(path, append: false);
			streamWriter.Write(Nickname);
		}
		string path2 = FileName.SetRider_LoadFile + FileName.SetRider_SlotChanger + FileName.Extension;
		if (File.Exists(path2))
		{
			SlotChanger = short.Parse(File.ReadAllText(path2));
			return;
		}
		using StreamWriter streamWriter2 = new StreamWriter(path2, append: false);
		streamWriter2.Write(SlotChanger);
	}
}
