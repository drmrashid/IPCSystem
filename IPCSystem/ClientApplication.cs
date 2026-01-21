using System.Threading;
using System.Net.Sockets;
using System.IO;
using System.Collections;

namespace IPCSystem
{
	/// <summary>
	/// Class to represent a client application connected to the IPC System.
	/// </summary>
	public class ClientApplication
	{
		private Socket m_connection;	// Connection to the client application
		private CommunicationManager m_cm;	// Reference to the CM

		// Object for data to server
		private NetworkStream m_socketStream;

		// Objects for writing and reading bytes to streams
		private BinaryWriter m_writer;
		private BinaryReader m_reader;

		// Name of the application
		//private string m_name;
		// ID of the application
		private ushort m_id;
		public ushort ApplicationID
		{
			get
			{
				return m_id;
			}
			set
			{
				m_id = value;
			}
		}

		private Queue m_outMessages;

		private Thread clientThread;
		
		public ClientApplication(Socket connection, CommunicationManager cm, ushort id)
		{
			// Assign argument values to class member values
			m_connection = connection;
			m_cm = cm;
			m_id = id;
			m_outMessages = new Queue();

			// Use socket to create NetworkStream object
			m_socketStream = new NetworkStream(m_connection);

			// Creates objects for writing and reading bytes across streams
			m_writer = new BinaryWriter(m_socketStream);
			m_reader = new BinaryReader(m_socketStream);
		}

		public void Start()
		{
			ThreadStart entryPoint = new ThreadStart(Run);
			clientThread = new Thread(entryPoint);
			clientThread.Name = "Client Thread";
			clientThread.Start();
		}

		public void Run()
		{
			while(!m_cm.Exit)
			{
				Thread.Sleep(100);
				if(!m_connection.Connected)
				{
					string msgText = "Disconnect:" + m_id.ToString();
					Message msg = new Message(0, msgText);
					m_cm.ProcessMessage(msg);
					break;
				}
				if(m_connection.Available > 0)
				{
					Message msg = new Message();
					try
					{
						msg.Read(m_reader);
					}
					catch{}
					m_cm.ProcessMessage(msg);

					Thread.Sleep(10);
				}
				if(m_outMessages.Count > 0)
				{
					Message msg;
					lock(m_outMessages)
					{
						msg = (Message)m_outMessages.Dequeue();
					}
					try
					{
						msg.Write(m_writer);
					}
					catch{}
					Thread.Sleep(10);
				}
			}
		}

		public void SendMessage(Message msg)
		{
			lock(m_outMessages)
			{
				m_outMessages.Enqueue(msg);
			}
		}
		~ClientApplication()
		{
			clientThread.Abort();
			m_writer.Close();
			m_reader.Close();
			m_socketStream.Close();
			m_connection.Close();
		}
	}
}
