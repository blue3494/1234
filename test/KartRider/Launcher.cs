using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Set_Data;

namespace KartRider;

public class Launcher : Form
{
	private string kartRiderDirectory;

	private string profilePath;

	public static string KartRider = "KartRider.exe";

	private Button Start_Button;

	private Label label_DeveloperName;

	public Launcher()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KartRider.Launcher));
		this.Start_Button = new System.Windows.Forms.Button();
		this.label_DeveloperName = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.Start_Button.Location = new System.Drawing.Point(22, 20);
		this.Start_Button.Name = "Start_Button";
		this.Start_Button.Size = new System.Drawing.Size(133, 23);
		this.Start_Button.TabIndex = 364;
		this.Start_Button.Text = "게임 실행";
		this.Start_Button.UseVisualStyleBackColor = true;
		this.Start_Button.Click += new System.EventHandler(Start_Button_Click);
		this.label_DeveloperName.AutoSize = true;
		this.label_DeveloperName.BackColor = System.Drawing.SystemColors.Control;
		this.label_DeveloperName.Font = new System.Drawing.Font("Segoe UI Emoji", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label_DeveloperName.ForeColor = System.Drawing.SystemColors.MenuHighlight;
		this.label_DeveloperName.Location = new System.Drawing.Point(2, 160);
		this.label_DeveloperName.Name = "label_DeveloperName";
		this.label_DeveloperName.Size = new System.Drawing.Size(30, 17);
		this.label_DeveloperName.TabIndex = 367;
		this.label_DeveloperName.Text = "Unk";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		base.ClientSize = new System.Drawing.Size(300, 180);
		base.Controls.Add(this.label_DeveloperName);
		base.Controls.Add(this.Start_Button);
		this.Font = new System.Drawing.Font("굴림", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Launcher";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Launcher";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(OnFormClosing);
		base.Load += new System.EventHandler(OnLoad);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void OnFormClosing(object sender, FormClosingEventArgs e)
	{
		if (Process.GetProcessesByName("KartRider").Length != 0)
		{
			LauncherSystem.MessageBoxType1();
			e.Cancel = true;
		}
	}

	private void OnLoad(object sender, EventArgs e)
	{
		if (File.Exists(KartRider))
		{
			if (Program.Developer_Name)
			{
				label_DeveloperName.Text = "KartRider PV:" + Program.Version + " (by WIZONE)";
			}
			else
			{
				label_DeveloperName.Text = "";
			}
			kartRiderDirectory = Environment.CurrentDirectory;
			string text = Path.Combine(kartRiderDirectory, "Profile");
			profilePath = Path.Combine(text, "launcher.xml");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			Console.WriteLine("Process: {0}", kartRiderDirectory + "\\" + KartRider);
			Console.WriteLine("Profile: {0}", profilePath);
			RouterListener.Start();
			StartingLoad_ALL.StartingLoad();
		}
		else
		{
			LauncherSystem.MessageBoxType3();
		}
	}

	private void Start_Button_Click(object sender, EventArgs e)
	{
		if (Process.GetProcessesByName("KartRider").Length != 0)
		{
			LauncherSystem.MessageBoxType2();
			return;
		}
		new Thread((ThreadStart)delegate
		{
			Start_Button.Enabled = false;
			string path = profilePath;
			string[] array = new string[3]
			{
				"<?xml version='1.0' encoding='UTF-16'?>\r\n<profile>\r\n<username>",
				SetRider.UserID,
				"</username>\r\n</profile>"
			};
			File.WriteAllText(path, string.Concat(array));
			Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = "/C START /D \"./\" \"\" \"KartRider.exe\" -profile:launcher",
				UseShellExecute = false,
				CreateNoWindow = true,
				WorkingDirectory = kartRiderDirectory
			};
			process.Start();
			Thread.Sleep(1000);
			Start_Button.Enabled = true;
		}).Start();
	}
}
