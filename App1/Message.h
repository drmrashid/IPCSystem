#pragma once
#include "afx.h"

class CMessage :
	public CObject
{
public:
	CMessage(const CMessage& msg);
	CMessage(unsigned short applicationID, CString data);
	CMessage(void);
	~CMessage(void);
private:
	unsigned short m_applicationID;
	unsigned short m_length;
	CString m_data;
public:
	unsigned short GetApplicationID(void);
	void SetApplicationID(unsigned short applicationID);
	CString GetData(void);
	void SetData(CString data);
	void Write(CArchive& arOut);
	void Read(CArchive& arIn);
	CMessage& operator=(const CMessage& msg)
	{
		m_applicationID = msg.m_applicationID;
		m_length = msg.m_length;
		m_data = msg.m_data;

		return *this;
	}
};
