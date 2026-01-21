// App1Dlg.h : header file
//

#include "Message.h"
#include <afxtempl.h>
#include "afxwin.h"
#include "afxmt.h"

#pragma once


// CApp1Dlg dialog
class CApp1Dlg : public CDialog
{
// Construction
public:
	CApp1Dlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	enum { IDD = IDD_APP1_DIALOG };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support


// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	DECLARE_MESSAGE_MAP()
private:
	CWinThread* m_clientThread;
	CList<CMessage, CMessage&> m_outMessages;
public:
	static UINT ClientThread(LPVOID pParam);
	bool m_exit;
	void ProcessMessage(CMessage& msg);
	CComboBox m_sendTo;
	CEdit m_recievedMessages;
	CEdit m_progID;
	CEdit m_CMActiveTime;
	afx_msg void OnBnClickedSend();
	CEdit m_messageToSend;
	CCriticalSection m_criticalSection;
	afx_msg void OnClose();
};
