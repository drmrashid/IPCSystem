// App1.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "App1.h"
#include "App1Dlg.h"
#include "afxsock.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CApp1App

BEGIN_MESSAGE_MAP(CApp1App, CWinApp)
	ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()


// CApp1App construction

CApp1App::CApp1App()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}


// The one and only CApp1App object

CApp1App theApp;


// CApp1App initialization

BOOL CApp1App::InitInstance()
{
	// InitCommonControls() is required on Windows XP if an application
	// manifest specifies use of ComCtl32.dll version 6 or later to enable
	// visual styles.  Otherwise, any window creation will fail.
	InitCommonControls();

	CWinApp::InitInstance();

	AfxEnableControlContainer();

	AfxSocketInit();


	CApp1Dlg dlg;
	m_pMainWnd = &dlg;
	INT_PTR nResponse = dlg.DoModal();
	if (nResponse == IDOK)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with OK
	}
	else if (nResponse == IDCANCEL)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with Cancel
	}

	// Since the dialog has been closed, return FALSE so that we exit the
	//  application, rather than start the application's message pump.
	return FALSE;
}
