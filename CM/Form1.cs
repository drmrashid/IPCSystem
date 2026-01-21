using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Net.Sockets;
using System.Threading;
using System.IO;
using IPCSystem;

namespace CM
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox Hours;
		private System.Windows.Forms.TextBox Milliseconds;
		private System.Windows.Forms.TextBox Minutes;
		private System.Windows.Forms.TextBox Seconds;
		private System.Windows.Forms.Timer Timer;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox RegisteredApplications;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox MessageToSend;
		private System.Windows.Forms.ComboBox SendTo;
		private System.Windows.Forms.Button Send;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox RecievedMessages;
		private System.ComponentModel.IContainer components;

		private CommunicationManager m_commManager;
		private Queue m_outMessages;
		private Thread m_clientThread;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
			m_commManager = new CommunicationManager(5000);
			m_commManager.Start();
			m_outMessages = new Queue();
			ThreadStart entryPoint = new ThreadStart(ClientThread);
			m_clientThread = new Thread(entryPoint);
			m_clientThread.Start();
			Timer.Start();
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
				if (m_commManager != null)
				{
					m_commManager.Exit = true;
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.label1 = new System.Windows.Forms.Label();
			this.Hours = new System.Windows.Forms.TextBox();
			this.Milliseconds = new System.Windows.Forms.TextBox();
			this.Minutes = new System.Windows.Forms.TextBox();
			this.Seconds = new System.Windows.Forms.TextBox();
			this.Timer = new System.Windows.Forms.Timer(this.components);
			this.label2 = new System.Windows.Forms.Label();
			this.RegisteredApplications = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.MessageToSend = new System.Windows.Forms.TextBox();
			this.SendTo = new System.Windows.Forms.ComboBox();
			this.Send = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.RecievedMessages = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(8, 8);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(88, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "CM Active time:";
			// 
			// Hours
			// 
			this.Hours.Location = new System.Drawing.Point(96, 8);
			this.Hours.Name = "Hours";
			this.Hours.Size = new System.Drawing.Size(32, 20);
			this.Hours.TabIndex = 1;
			this.Hours.Text = "0";
			// 
			// Milliseconds
			// 
			this.Milliseconds.Location = new System.Drawing.Point(216, 8);
			this.Milliseconds.Name = "Milliseconds";
			this.Milliseconds.Size = new System.Drawing.Size(32, 20);
			this.Milliseconds.TabIndex = 2;
			this.Milliseconds.Text = "0";
			// 
			// Minutes
			// 
			this.Minutes.Location = new System.Drawing.Point(136, 8);
			this.Minutes.Name = "Minutes";
			this.Minutes.Size = new System.Drawing.Size(32, 20);
			this.Minutes.TabIndex = 3;
			this.Minutes.Text = "0";
			// 
			// Seconds
			// 
			this.Seconds.Location = new System.Drawing.Point(176, 8);
			this.Seconds.Name = "Seconds";
			this.Seconds.Size = new System.Drawing.Size(32, 20);
			this.Seconds.TabIndex = 4;
			this.Seconds.Text = "0";
			// 
			// Timer
			// 
			this.Timer.Interval = 1;
			this.Timer.Tick += new System.EventHandler(this.Timer_Tick);
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(320, 8);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(128, 16);
			this.label2.TabIndex = 5;
			this.label2.Text = "Registered Applications:";
			// 
			// RegisteredApplications
			// 
			this.RegisteredApplications.Location = new System.Drawing.Point(320, 24);
			this.RegisteredApplications.Multiline = true;
			this.RegisteredApplications.Name = "RegisteredApplications";
			this.RegisteredApplications.Size = new System.Drawing.Size(184, 240);
			this.RegisteredApplications.TabIndex = 6;
			this.RegisteredApplications.Text = "";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(8, 48);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(88, 16);
			this.label3.TabIndex = 7;
			this.label3.Text = "Send Message:";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(8, 72);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(48, 16);
			this.label4.TabIndex = 8;
			this.label4.Text = "Send to:";
			// 
			// MessageToSend
			// 
			this.MessageToSend.Location = new System.Drawing.Point(96, 48);
			this.MessageToSend.Name = "MessageToSend";
			this.MessageToSend.Size = new System.Drawing.Size(208, 20);
			this.MessageToSend.TabIndex = 9;
			this.MessageToSend.Text = "";
			// 
			// SendTo
			// 
			this.SendTo.Location = new System.Drawing.Point(96, 72);
			this.SendTo.Name = "SendTo";
			this.SendTo.Size = new System.Drawing.Size(121, 21);
			this.SendTo.TabIndex = 10;
			// 
			// Send
			// 
			this.Send.Location = new System.Drawing.Point(96, 96);
			this.Send.Name = "Send";
			this.Send.TabIndex = 11;
			this.Send.Text = "Send";
			this.Send.Click += new System.EventHandler(this.Send_Click);
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(8, 136);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(112, 16);
			this.label5.TabIndex = 12;
			this.label5.Text = "Recieved Messages";
			// 
			// RecievedMessages
			// 
			this.RecievedMessages.Location = new System.Drawing.Point(8, 152);
			this.RecievedMessages.Multiline = true;
			this.RecievedMessages.Name = "RecievedMessages";
			this.RecievedMessages.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.RecievedMessages.Size = new System.Drawing.Size(296, 112);
			this.RecievedMessages.TabIndex = 13;
			this.RecievedMessages.Text = "";
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(512, 273);
			this.Controls.AddRange(new System.Windows.Forms.Control[] {
																		  this.RecievedMessages,
																		  this.label5,
																		  this.Send,
																		  this.SendTo,
																		  this.MessageToSend,
																		  this.label4,
																		  this.label3,
																		  this.RegisteredApplications,
																		  this.label2,
																		  this.Seconds,
																		  this.Minutes,
																		  this.Milliseconds,
																		  this.Hours,
																		  this.label1});
			this.Name = "Form1";
			this.Text = "CM - .Net C# project";
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		private void Timer_Tick(object sender, System.EventArgs e)
		{
			int milliseconds = Int16.Parse(Milliseconds.Text);
			milliseconds++;
			if (milliseconds == 100)
			{
				int seconds = Int16.Parse(Seconds.Text);
				seconds++;
				if (seconds == 60)
				{
					int minutes = Int16.Parse(Minutes.Text);
					minutes++;
					if (minutes == 60)
					{
						int hours = Int16.Parse(Hours.Text);
						hours++;
						Hours.Text = hours.ToString();
						minutes = 0;
					}
					Minutes.Text = minutes.ToString();
					seconds = 0;
				}
				Seconds.Text = seconds.ToString();
				milliseconds = 0;
			}
			Milliseconds.Text = milliseconds.ToString();
			if(milliseconds == 0)
			{
				string text = "Time:" + Hours.Text + ":" + Minutes.Text + ":" + 
					Seconds.Text + ":" + Milliseconds.Text;
				IPCSystem.Message msg = new IPCSystem.Message(0, text);
				lock(m_outMessages)
				{
					m_outMessages.Enqueue(msg);
				}
			}
		}

		public void ClientThread()
		{
			TcpClient client = new TcpClient();
			client.Connect("localhost", 5000);
			NetworkStream networkStream = client.GetStream();
			BinaryReader reader = new BinaryReader(networkStream);
			BinaryWriter writer = new BinaryWriter(networkStream);
			while(!m_commManager.Exit)
			{
				Thread.Sleep(100);
				
				if(networkStream.DataAvailable)
				{
					IPCSystem.Message msg = new IPCSystem.Message();
					msg.Read(reader);
					ProcessMessage(msg);
				}
				if(m_outMessages.Count > 0)
				{
					IPCSystem.Message msg;
					lock(m_outMessages)
					{
						msg = (IPCSystem.Message)m_outMessages.Dequeue();
					}
					msg.Write(writer);
				}
			}

		}

		public void ProcessMessage(IPCSystem.Message msg)
		{
			if(msg.Data.StartsWith("Connect"))
			{
				SendTo.Items.Add(msg.Data.Substring(msg.Data.IndexOf(":") + 1));
				RegisteredApplications.Text += msg.Data.Substring(msg.Data.IndexOf(":") + 1) + "\r\n";
			}
			if(msg.Data.StartsWith("Text"))
			{
				RecievedMessages.Text +=  msg.Data.Substring(msg.Data.IndexOf(":") + 1) + "\r\n";
			}
			if(msg.Data.StartsWith("Disconnect"))
			{
				SendTo.Items.Remove(msg.Data.Substring(msg.Data.IndexOf(":") + 1));
				RegisteredApplications.Text = "";
				foreach(string id in SendTo.Items)
					RegisteredApplications.Text += id + "\r\n";
			}

		}

		private void Send_Click(object sender, System.EventArgs e)
		{
			IPCSystem.Message msg = new IPCSystem.Message(
										UInt16.Parse(SendTo.Text), 
										"Text:" + MessageToSend.Text );
			lock(m_outMessages)
			{
				m_outMessages.Enqueue(msg);
			}
		}
	}
}
