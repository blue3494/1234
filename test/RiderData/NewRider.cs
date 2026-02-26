using KartRider;
using KartRider.IO;
using Set_Data;

namespace RiderData;

public static class NewRider
{
	public static short Value1 = 30000;

	public static short Value2 = 1;

	public static void LoadItemData()
	{
		Kart();
		Character();
		HeadBand();
		Goggle();
		Balloon();
		SlotItem();
		Plate();
		Paint();
		NewRiderData();
	}

	public static void NewRiderData()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderPacket");
		outPacket.WriteByte(1);
		outPacket.WriteString(SetRider.Nickname);
		outPacket.WriteInt();
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteByte(4);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(0);
		outPacket.WriteShort(SetRiderItem.Set_Character);
		outPacket.WriteShort(SetRiderItem.Set_Paint);
		outPacket.WriteShort(SetRiderItem.Set_Kart);
		outPacket.WriteShort(SetRiderItem.Set_Plate);
		outPacket.WriteShort(SetRiderItem.Set_Goggle);
		outPacket.WriteShort(SetRiderItem.Set_Balloon);
		outPacket.WriteShort(0);
		outPacket.WriteShort(SetRiderItem.Set_HeadBand);
		outPacket.WriteShort(0);
		outPacket.WriteString("위즈원이만들었음");
		outPacket.WriteInt(55555);
		for (int i = 0; i < 15; i++)
		{
			outPacket.WriteInt();
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void Kart()
	{
		int num = 72;
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		outPacket.WriteInt(num);
		for (short num2 = 1; num2 <= num; num2++)
		{
			outPacket.WriteShort(3);
			outPacket.WriteShort(num2);
			outPacket.WriteShort(Value2);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void Paint()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		int num = 11;
		outPacket.WriteInt(num);
		for (short num2 = 1; num2 <= num; num2++)
		{
			outPacket.WriteShort(2);
			outPacket.WriteShort(num2);
			outPacket.WriteShort(Value2);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void Character()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		int num = 16;
		outPacket.WriteInt(num);
		for (short num2 = 1; num2 <= num; num2++)
		{
			outPacket.WriteShort(1);
			outPacket.WriteShort(num2);
			outPacket.WriteShort(Value2);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void Plate()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		int num = 43;
		outPacket.WriteInt(num);
		for (short num2 = 1; num2 <= num; num2++)
		{
			outPacket.WriteShort(4);
			outPacket.WriteShort(num2);
			outPacket.WriteShort(Value2);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void Balloon()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		outPacket.WriteInt(25);
		for (short num = 1; num <= 25; num++)
		{
			outPacket.WriteShort(9);
			outPacket.WriteShort(num);
			outPacket.WriteShort(Value1);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void Goggle()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		int num = 5;
		outPacket.WriteInt(num);
		for (short num2 = 1; num2 <= num; num2++)
		{
			outPacket.WriteShort(8);
			outPacket.WriteShort(num2);
			outPacket.WriteShort(Value2);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void HeadBand()
	{
		using OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket");
		int num = 6;
		outPacket.WriteInt(num);
		for (short num2 = 1; num2 <= num; num2++)
		{
			outPacket.WriteShort(11);
			outPacket.WriteShort(num2);
			outPacket.WriteShort(Value1);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket);
	}

	public static void SlotItem()
	{
		using (OutPacket outPacket = new OutPacket("LoRpGetRiderItemPacket"))
		{
			outPacket.WriteInt(1);
			outPacket.WriteShort(7);
			outPacket.WriteShort(1);
			outPacket.WriteShort(SetRider.SlotChanger);
			outPacket.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket.WriteByte(0);
			outPacket.WriteShort(-1);
			outPacket.WriteShort(0);
			RouterListener.MySession.Client.Send(outPacket);
		}
		using (OutPacket outPacket2 = new OutPacket("LoRpGetRiderItemPacket"))
		{
			outPacket2.WriteInt(1);
			outPacket2.WriteShort(13);
			outPacket2.WriteShort(1);
			outPacket2.WriteShort(1);
			outPacket2.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket2.WriteByte(0);
			outPacket2.WriteShort(-1);
			outPacket2.WriteShort(0);
			RouterListener.MySession.Client.Send(outPacket2);
		}
		using (OutPacket outPacket3 = new OutPacket("LoRpGetRiderItemPacket"))
		{
			int num = 2;
			outPacket3.WriteInt(num);
			for (short num2 = 1; num2 <= num; num2++)
			{
				outPacket3.WriteShort(6);
				outPacket3.WriteShort(num2);
				outPacket3.WriteShort(1);
				outPacket3.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
				outPacket3.WriteByte(0);
				outPacket3.WriteShort(-1);
				outPacket3.WriteShort(0);
			}
			RouterListener.MySession.Client.Send(outPacket3);
		}
		using (OutPacket outPacket4 = new OutPacket("LoRpGetRiderItemPacket"))
		{
			int num3 = 2;
			outPacket4.WriteInt(num3);
			for (short num4 = 1; num4 <= num3; num4++)
			{
				outPacket4.WriteShort(10);
				outPacket4.WriteShort(num4);
				outPacket4.WriteShort(1);
				outPacket4.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
				outPacket4.WriteByte(0);
				outPacket4.WriteShort(-1);
				outPacket4.WriteShort(0);
			}
			RouterListener.MySession.Client.Send(outPacket4);
		}
		using OutPacket outPacket5 = new OutPacket("LoRpGetRiderItemPacket");
		int num5 = 6;
		outPacket5.WriteInt(num5);
		for (short num6 = 1; num6 <= num5; num6++)
		{
			outPacket5.WriteShort(14);
			outPacket5.WriteShort(num6);
			outPacket5.WriteShort(1);
			outPacket5.WriteByte(Program.PreventItem ? ((byte)1) : ((byte)0));
			outPacket5.WriteByte(0);
			outPacket5.WriteShort(-1);
			outPacket5.WriteShort(0);
		}
		RouterListener.MySession.Client.Send(outPacket5);
	}
}
