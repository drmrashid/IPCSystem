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

namespace App2
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private System.Windows.Forms.TextBox RecievedMessages;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox CMActiveTime;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox MessageToSend;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.ComboBox SendTo;
		private System.Windows.Forms.Button Send;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox ProgID;

		private Queue m_outMessages;
		private Thread m_clientThread;
		private bool m_exit;

		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
			m_exit = false;
			m_outMessages = new Queue();
			ThreadStart entryPoint = new ThreadStart(ClientThread);
			m_clientThread = new Thread(entryPoint);
			m_clientThread.Start();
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
				m_exit = true;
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
			this.RecievedMessages = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.CMActiveTime = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.MessageToSend = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.SendTo = new System.Windows.Forms.ComboBox();
			this.Send = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.ProgID = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// RecievedMessages
			// 
			this.RecievedMessages.Location = new System.Drawing.Point(8, 24);
			this.RecievedMessages.Multiline = true;
			this.RecievedMessages.Name = "RecievedMessages";
			this.RecievedMessages.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.RecievedMessages.Size = new System.Drawing.Size(336, 104);
			this.RecievedMessages.TabIndex = 0;
			this.RecievedMessages.Text = "";
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(8, 8);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(112, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Recieved Messages";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(352, 8);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 16);
			this.label2.TabIndex = 2;
			this.label2.Text = "CM Active Time";
			// 
			// CMActiveTime
			// 
			this.CMActiveTime.Location = new System.Drawing.Point(352, 24);
			this.CMActiveTime.Multiline = true;
			this.CMActiveTime.Name = "CMActiveTime";
			this.CMActiveTime.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.CMActiveTime.Size = new System.Drawing.Size(128, 208);
			this.CMActiveTime.TabIndex = 3;
			this.CMActiveTime.Text = "";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(8, 136);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(56, 16);
			this.label3.TabIndex = 4;
			this.label3.Text = "Message";
			// 
			// MessageToSend
			// 
			this.MessageToSend.Location = new System.Drawing.Point(64, 136);
			this.MessageToSend.Name = "MessageToSend";
			this.MessageToSend.Size = new System.Drawing.Size(280, 20);
			this.MessageToSend.TabIndex = 5;
			this.MessageToSend.Text = "";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(8, 160);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(48, 16);
			this.label4.TabIndex = 6;
			this.label4.Text = "Send To";
			// 
			// SendTo
			// 
			this.SendTo.Location = new System.Drawing.Point(64, 160);
			this.SendTo.Name = "SendTo";
			this.SendTo.Size = new System.Drawing.Size(112, 21);
			this.SendTo.TabIndex = 7;
			// 
			// Send
			// 
			this.Send.Location = new System.Drawing.Point(64, 184);
			this.Send.Name = "Send";
			this.Send.TabIndex = 8;
			this.Send.Text = "Send";
			this.Send.Click += new System.EventHandler(this.Send_Click);
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(8, 208);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(48, 16);
			this.label5.TabIndex = 9;
			this.label5.Text = "Prog ID";
			// 
			// ProgID
			// 
			this.ProgID.Location = new System.Drawing.Point(64, 208);
			this.ProgID.Name = "ProgID";
			this.ProgID.Size = new System.Drawing.Size(72, 20);
			this.ProgID.TabIndex = 10;
			this.ProgID.Text = "";
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(488, 237);
			this.Controls.AddRange(new System.Windows.Forms.Control[] {
																		  this.ProgID,
																		  this.label5,
																		  this.Send,
																		  this.SendTo,
																		  this.label4,
																		  this.MessageToSend,
																		  this.label3,
																		  this.CMActiveTime,
																		  this.label2,
																		  this.label1,
																		  this.RecievedMessages});
			this.Name = "Form1";
			this.Text = "App2 - .Net C# project";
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
		
		public void ClientThread()
		{
			TcpClient client = new TcpClient();
			client.Connect("localhost", 5000);
			NetworkStream networkStream = client.GetStream();
			BinaryReader reader = new BinaryReader(networkStream);
			BinaryWriter writer = new BinaryWriter(networkStream);
			while(!m_exit)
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
			}
			if(msg.Data.StartsWith("Text"))
			{
				RecievedMessages.Text +=  msg.Data.Substring(msg.Data.IndexOf(":") + 1) + "\r\n";
			}
			if(msg.Data.StartsWith("ID"))
			{
				ProgID.Text = msg.Data.Substring(msg.Data.IndexOf(":") + 1);
			}
			if(msg.Data.StartsWith("Time"))
			{
				CMActiveTime.Text += msg.Data.Substring(msg.Data.IndexOf(":") + 1) + "\r\n";
			}
			if(msg.Data.StartsWith("Disconnect"))
			{
				string id = msg.Data.Substring(msg.Data.IndexOf(":") + 1);
				SendTo.Items.Remove(id);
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
