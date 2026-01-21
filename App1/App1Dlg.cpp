// App1Dlg.cpp : implementation file
//

#include "stdafx.h"
#include "App1.h"
#include "App1Dlg.h"
#include "afxsock.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CAboutDlg dialog used for App About

class CAboutDlg : public CDialog
{
public:
	CAboutDlg();

// Dialog Data
	enum { IDD = IDD_ABOUTBOX };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support

// Implementation
protected:
	DECLARE_MESSAGE_MAP()
};

CAboutDlg::CAboutDlg() : CDialog(CAboutDlg::IDD)
{
}

void CAboutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
}

BEGIN_MESSAGE_MAP(CAboutDlg, CDialog)
END_MESSAGE_MAP()


// CApp1Dlg dialog



CApp1Dlg::CApp1Dlg(CWnd* pParent /*=NULL*/)
	: CDialog(CApp1Dlg::IDD, pParent)
	, m_clientThread(NULL)
	, m_exit(false)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CApp1Dlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_SEND_TO, m_sendTo);
	DDX_Control(pDX, IDC_RECIEVED_MESSAGES, m_recievedMessages);
	DDX_Control(pDX, IDC_PROG_ID, m_progID);
	DDX_Control(pDX, IDC_ACTIVE_TIME, m_CMActiveTime);
	DDX_Control(pDX, IDC_MESSAGE_TO_SEND, m_messageToSend);
}

BEGIN_MESSAGE_MAP(CApp1Dlg, CDialog)
	ON_WM_SYSCOMMAND()
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	//}}AFX_MSG_MAP
	ON_BN_CLICKED(IDC_SEND, OnBnClickedSend)
	ON_WM_CLOSE()
END_MESSAGE_MAP()


// CApp1Dlg message handlers

BOOL CApp1Dlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Add "About..." menu item to system menu.

	// IDM_ABOUTBOX must be in the system command range.
	ASSERT((IDM_ABOUTBOX & 0xFFF0) == IDM_ABOUTBOX);
	ASSERT(IDM_ABOUTBOX < 0xF000);

	CMenu* pSysMenu = GetSystemMenu(FALSE);
	if (pSysMenu != NULL)
	{
		CString strAboutMenu;
		strAboutMenu.LoadString(IDS_ABOUTBOX);
		if (!strAboutMenu.IsEmpty())
		{
			pSysMenu->AppendMenu(MF_SEPARATOR);
			pSysMenu->AppendMenu(MF_STRING, IDM_ABOUTBOX, strAboutMenu);
		}
	}

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon

	// TODO: Add extra initialization here
	m_exit = false;
	m_clientThread = AfxBeginThread(ClientThread, this);
	
	return TRUE;  // return TRUE  unless you set the focus to a control
}

void CApp1Dlg::OnSysCommand(UINT nID, LPARAM lParam)
{
	if ((nID & 0xFFF0) == IDM_ABOUTBOX)
	{
		CAboutDlg dlgAbout;
		dlgAbout.DoModal();
	}
	else
	{
		CDialog::OnSysCommand(nID, lParam);
	}
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CApp1Dlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, reinterpret_cast<WPARAM>(dc.GetSafeHdc()), 0);

		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

// The system calls this function to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CApp1Dlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

UINT CApp1Dlg::ClientThread(LPVOID pParam)
{
	CApp1Dlg* pDlg = (CApp1Dlg*)pParam;
	CSocket sockClient;
	sockClient.Create();
	sockClient.Connect("127.0.0.1", 5000);
	int ret = sockClient.GetLastError();
	CSocketFile file(&sockClient);
	CArchive arIn(&file, CArchive::load);
	CArchive arOut(&file, CArchive::store);
	while(pDlg->m_exit == false)
	{
		Sleep(100);
		DWORD dw;
		sockClient.IOCtl(FIONREAD, &dw);
		if(dw != 0)
		{
			CMessage msg;
			msg.Read(arIn);
			pDlg->ProcessMessage(msg);
		}
		pDlg->m_criticalSection.Lock();
		if(!pDlg->m_outMessages.IsEmpty())
		{
			CMessage msg = pDlg->m_outMessages.GetHead();
			msg.Write(arOut);
			pDlg->m_outMessages.RemoveHead();
		}
		pDlg->m_criticalSection.Unlock();
	}
	arIn.Close();
	arOut.Close();
	file.Close();
	sockClient.Close();
	pDlg->m_exit = false;
	return 0;
}

void CApp1Dlg::ProcessMessage(CMessage& msg)
{
	if(msg.GetData().Find("Connect") == 0)
	{
		m_sendTo.AddString(msg.GetData().Mid(msg.GetData().Find(':') + 1));
	}
	if(msg.GetData().Find("Text") == 0)
	{
		CString text;
		m_recievedMessages.GetWindowText(text);
		text += "\r\n";
		text += msg.GetData().Mid(msg.GetData().Find(':') + 1);
		m_recievedMessages.SetWindowText(text);
	}
	if(msg.GetData().Find("ID") == 0)
	{
		CString text;
		text = msg.GetData().Mid(msg.GetData().Find(':') + 1);
		m_progID.SetWindowText(text);
	}
	if(msg.GetData().Find("Time") == 0)
	{
		CString text;
		m_CMActiveTime.GetWindowText(text);
		text += "\r\n";
		text += msg.GetData().Mid(msg.GetData().Find(':') + 1);
		m_CMActiveTime.SetWindowText(text);
	}
	if(msg.GetData().Find("Disconnect") == 0)
	{
		CString id = msg.GetData().Mid(msg.GetData().Find(':') + 1);
		CString temp;
		for(int i = 0; i < m_sendTo.GetCount(); i++)
		{
			m_sendTo.GetLBText(i, temp);
			if(temp == id)
			{
				m_sendTo.DeleteString(i);
				break;
			}
		}
	}
}

void CApp1Dlg::OnBnClickedSend()
{
	CString text;
	m_sendTo.GetWindowText(text);
	int appID = atoi(text);
	m_messageToSend.GetWindowText(text);
	text = "Text:" + text;
	CMessage msg(appID, text);
	m_criticalSection.Lock();
	m_outMessages.AddTail(msg);
	m_criticalSection.Unlock();
}

void CApp1Dlg::OnClose()
{
	m_exit = true;
	while(m_exit)
		Sleep(100);
	CDialog::OnClose();
}
