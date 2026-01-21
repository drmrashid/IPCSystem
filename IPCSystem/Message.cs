using System;
using System.IO;

namespace IPCSystem
{
	/// <summary>
	/// 
	/// </summary>
	public class Message
	{
		private ushort m_applicationID;
		public ushort ApplicationID
		{
			get
			{
				return m_applicationID;
			}
			set
			{
				m_applicationID = value;
			}
		}
		private ushort m_length;
		private string m_data;
		public string Data
		{
			get
			{
				return m_data;
			}
			set
			{
				m_length = (ushort)value.Length;
				m_data = value;
			}
		}

		public Message(ushort applicationID, string data)
		{
			m_applicationID = applicationID;
			m_length = (ushort)data.Length;
			m_data = data;
		}

		public Message()
		{
			m_applicationID = 0;
			m_length = 0;
			m_data = "";
		}

		public void Read(BinaryReader reader)
		{
			m_applicationID = reader.ReadUInt16();
			m_length = reader.ReadUInt16();
			char[] data = reader.ReadChars(m_length);
			m_data = "";
			foreach(char c in data)
				m_data += c;
			//m_data. = (reader.ReadChars(m_length)).ToString();
		}

		public void Write(BinaryWriter writer)
		{
			writer.Write(m_applicationID);
			writer.Write(m_length);
			writer.Write(m_data.ToCharArray(), 0, m_length);
		}
	}
}
