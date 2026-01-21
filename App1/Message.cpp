#include "StdAfx.h"
#include "message.h"

CMessage::CMessage(const CMessage& msg)
{
	m_applicationID = msg.m_applicationID;
	m_length = msg.m_length;
	m_data = msg.m_data;
}

CMessage::CMessage(unsigned short applicationID, CString data)
{
	m_applicationID = applicationID;
	m_length = data.GetLength();
	m_data = data;
}

CMessage::CMessage(void)
: m_applicationID(0)
, m_length(0)
, m_data(_T(""))
{
}

CMessage::~CMessage(void)
{
}

unsigned short CMessage::GetApplicationID(void)
{
	return m_applicationID;
}

void CMessage::SetApplicationID(unsigned short applicationID)
{
	m_applicationID = applicationID;
}

CString CMessage::GetData(void)
{
	return m_data;
}

void CMessage::SetData(CString data)
{
	m_length = data.GetLength();
	m_data = data;
}

void CMessage::Write(CArchive& arOut)
{
	arOut << m_applicationID;
	arOut << m_length;
	arOut.WriteString(m_data);
	arOut.Flush();
}

void CMessage::Read(CArchive& arIn)
{
	arIn >> m_applicationID;
	arIn >> m_length;
	m_data = _T("");
	char c;
	for(int i = 0; i < m_length; i++)
	{
		arIn >> c;
		m_data += c;
	}
}