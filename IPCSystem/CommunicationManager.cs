using System;
using System.Threading;
using System.Net.Sockets;
using System.Collections;

namespace IPCSystem
{
	/// <summary>
	/// Class to manage the inter process communnication.
	/// </summary>
	public class CommunicationManager
	{
		// Array to store ClientApplication objects
		private ArrayList m_clientApplications;

		// Array to store messages which are to be processed by the CM
		private Queue m_messages;

		private int m_port;
		private ushort m_currentClients;

		private TcpListener m_tcpListener;

		private bool m_exit;
		public bool Exit
		{
			get
			{
				return m_exit;
			}
			set
			{
				m_exit = value;
			}
		}

		private Thread m_tcpListenerThread;
		private Thread m_messageProcessingThread;

		public CommunicationManager(int port)
		{
			// 
			// TODO: Add constructor logic here
			//
			m_port = port;
			m_currentClients = 0;
			m_tcpListener = new TcpListener(m_port);
			m_exit = false;
			m_clientApplications = new ArrayList();
			m_messages = new Queue();
		}

		public ClientApplication GetClient(ushort appID)
		{
			lock(m_clientApplications)
			{
				foreach(ClientApplication capp in m_clientApplications)
					if(capp.ApplicationID == appID)
						return capp;
			}
			return null;
		}

		public void AcceptConnections()
		{
			m_tcpListener.Start();

			while(!m_exit)
			{
				Thread.Sleep(100);
				if (m_tcpListener.Pending())
				{
					Socket connection = m_tcpListener.AcceptSocket();
					ClientApplication capp = new ClientApplication(connection,
													this, ++m_currentClients);
					capp.Start();
					lock(m_clientApplications)
					{
						m_clientApplications.Add(capp);
					}
					string msgText = "Connect:" + capp.ApplicationID.ToString();
					Message msg = new Message(0, msgText);
					ProcessMessage(msg);
					msgText = "ID:" + capp.ApplicationID.ToString();
					msg = new Message(capp.ApplicationID, msgText);
					ProcessMessage(msg);
					lock(m_clientApplications)
					{
						foreach(ClientApplication app in m_clientApplications)
						{
							if(app.ApplicationID != capp.ApplicationID)
							{
								msgText = "Connect:" + app.ApplicationID.ToString();
								msg = new Message(capp.ApplicationID, msgText);
								ProcessMessage(msg);
							}
						}
					}
				}
			}
		}

		public void ProcessMessages()
		{
			while(!m_exit)
			{
				Thread.Sleep(100);
				Message msg;
				lock(m_messages)
				{
					if(m_messages.Count > 0)
						msg = (Message)m_messages.Dequeue();
					else
						continue;
				}
				if(msg.ApplicationID == 0)
				{
					lock(m_clientApplications)
					{
						foreach(ClientApplication capp in m_clientApplications)
							capp.SendMessage(msg);
					}
				}
				else
				{
					ClientApplication capp = GetClient(msg.ApplicationID);
					if(capp != null)
						capp.SendMessage(msg);
				}
			}
		}

		public void Start()
		{
			ThreadStart entryPoint = new ThreadStart(AcceptConnections);
			m_tcpListenerThread = new Thread(entryPoint);
			m_tcpListenerThread.Name = "TCP Listener";
			m_tcpListenerThread.Start();
			entryPoint = new ThreadStart(ProcessMessages);
			m_messageProcessingThread = new Thread(entryPoint);
			m_messageProcessingThread.Name = "Message Processor";
			m_messageProcessingThread.Start();
		}

		public void ProcessMessage(Message msg)
		{
			lock(m_messages)
			{
				m_messages.Enqueue(msg);
			}
		}
		~CommunicationManager()
		{
			m_tcpListenerThread.Abort();
			m_messageProcessingThread.Abort();
			m_tcpListener.Stop();
		}
	}

}
