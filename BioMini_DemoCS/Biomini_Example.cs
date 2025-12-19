using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BioMini_DemoCS;
using Newtonsoft.Json;
 

namespace Xperix
{
    public partial class BiominiExampe_CSharp : Form
    {
        //=========================================================================//
        //Wajeeh
        private int m_nFingerIndex = 0; // Default to Left Thumb
                                        
        private string nicNumber;
        private string areaName;
        private string contactnumber;

        //Wajeeh

        UFScannerManager m_ScannerManager;
        UFMatcher m_Matcher;
        string m_strError;
        byte[][] m_template1;
        int[] m_template_size1;
        byte[][] m_template2;
        int[] m_template_size2;
        int m_template_num;
        string[] m_UserID;
        int m_quality;
        int m_nType;
        //
        byte[] m_pUFTemplateBuf;
        int[] m_pUFTemplateBufSize;
        byte[] m_pISOTemplateBuf;
        int[] m_pISOTemplateBufSize;
        //
        const int MAX_TEMPLATE_SIZE = 2048;
        const int MAX_TEMPLATE_NUM = 50;

        const int MAX_USERID_SIZE = 10;
        const int MAX_TEMPLATE_INPUT_NUM = 4;
        const int MAX_TEMPLATE_OUTPUT_NUM = 2;

        const int FINGERDATA_COL_SERIAL = 0;
        const int FINGERDATA_COL_USERID = 1;
        const int FINGERDATA_COL_TEMPLATE1 = 2;
        const int FINGERDATA_COL_TEMPLATE2 = 3;

        public BiominiExampe_CSharp(string nic, string area, string contactnumber)
        {
            InitializeComponent();
            this.nicNumber = nic;
            this.areaName = area;
            this.contactnumber = contactnumber;
        }
        //Wajeeh
        private void cbFingerIndex_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_nFingerIndex = cbFingerIndex.SelectedIndex;
        }
        //Wajeeh


        private void Biomini_Demo_Load(object sender, EventArgs e)
        {
            int i;

            //Wajeeh
            cbFingerIndex.SelectedIndex = 0;
            //Wajeeh

            // Set initial values
            cbSecurityLevel.SelectedIndex = 3;
            cbQuality.SelectedIndex = 5;

            m_template1 = new byte[MAX_TEMPLATE_NUM][];
            m_template2 = new byte[MAX_TEMPLATE_NUM][];
            for (i = 0; i < MAX_TEMPLATE_NUM; i++)
            {
                m_template1[i] = new byte[MAX_TEMPLATE_SIZE];
                m_template2[i] = new byte[MAX_TEMPLATE_SIZE];
            }
            m_template_size1 = new int[MAX_TEMPLATE_NUM];
            m_template_size2 = new int[MAX_TEMPLATE_NUM];

            m_template_num = 0;
            m_UserID = new string[MAX_TEMPLATE_NUM];

            m_quality = 40;

            m_ScannerManager = new UFScannerManager(this);

            m_pUFTemplateBuf = new byte[MAX_TEMPLATE_SIZE * 20];
            Array.Clear(m_pUFTemplateBuf, 0, m_pUFTemplateBuf.Length);
            m_pUFTemplateBufSize = new int[20];
            for (i = 0; i < 20; i++) m_pUFTemplateBufSize[i] = 0;

            m_pISOTemplateBuf = new byte[MAX_TEMPLATE_SIZE * 20];
            Array.Clear(m_pISOTemplateBuf, 0, m_pISOTemplateBuf.Length);
            m_pISOTemplateBufSize = new int[20];
            for (i = 0; i < 20; i++) m_pISOTemplateBufSize[i] = 0;

            lvFingerDataList.Columns.Add("Serial", 50, HorizontalAlignment.Left);
            lvFingerDataList.Columns.Add("UserID", 60, HorizontalAlignment.Left);
            lvFingerDataList.Columns.Add("Template1", 74, HorizontalAlignment.Left);
            lvFingerDataList.Columns.Add("Template2", 74, HorizontalAlignment.Left);

            rbtnOneTemplateNormal.Checked = true;


            //=========================================================================//
            // Create matcher
            //=========================================================================//
            m_Matcher = new UFMatcher();

            if (m_Matcher.InitResult == UFM_STATUS.OK)
                tbxMessage.AppendText("UFMatcher Init: OK\r\n");
            else
            {
                UFMatcher.GetErrorString(m_Matcher.InitResult, out m_strError);
                tbxMessage.AppendText("UFMatcher Init: " + m_strError + "\r\n");
            }

            GetMatcherSettings(m_Matcher);
            //=========================================================================//


            cbScanTemplateType.Items.Add("XPERIX");
            cbScanTemplateType.Items.Add("ISO19794-2");
            cbScanTemplateType.Items.Add("ANSI378");
            cbScanTemplateType.Items.Add("ISO_CARD_COMPACT");
            cbScanTemplateType.Items.Add("ISO_CARD_NOMAL");
            cbScanTemplateType.SelectedIndex = 0;
        }

        int fGetTemplateType()
        {
            switch (this.cbScanTemplateType.SelectedIndex)
            {
                case 0: return 2001;    // Xperix
                case 1: return 2002;    // ISO19794-2
                case 2: return 2003;    // ANSI378   
                case 3: return 2004;    // ISO CARD COMPACT
                case 4: return 2005;    // ISO CARD NOMAL
                default: return 2001;
            }
        }

        private void Biomini_Demo_FormClosing(object sender, FormClosingEventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            ufs_res = Scanner.RemoveScannerCallback();
            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText("UFScanner RemoveScannerCallback: OK\r\n");
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner RemoveScannerCallback: " + m_strError + "\r\n");
            }

            btnUninit_Click(sender, e);
        }
        //=========================================================================//

        //=========================================================================//
        /// <summary>
        /// The main entry point for the application.
        /// </summary>


        //=========================================================================//
        private void AddRow(int Serial, string UserID, bool bTemplate1, bool bTemplate2)
        {
            ListViewItem listItem = lvFingerDataList.Items.Add(Convert.ToString(Serial));
            listItem.SubItems.Add(UserID);
            listItem.SubItems.Add((bTemplate1) ? "O" : "X");
            listItem.SubItems.Add((bTemplate2) ? "O" : "X");
        }

        private void UpdateFingerDataList()
        {
            int i;

            lvFingerDataList.Items.Clear();

            for (i = 0; i < m_template_num; i++)
            {
                AddRow(i, m_UserID[i], (m_template_size1[i] != 0), (m_template_size2[i] != 0));
            }
        }

        private void GetScannerTypeString(UFS_SCANNER_TYPE ScannerType, out string strScannerType)
        {
            if (ScannerType == UFS_SCANNER_TYPE.SFR200)
            {
                strScannerType = "SFR200";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.SFR300)
            {
                strScannerType = "SFR300";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.SFR300v2)
            {
                strScannerType = "SFR300v2";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.SFR500)
            {
                strScannerType = "BioMini Plus";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.SFR550)
            {
                strScannerType = "BioMini Plus 2";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.SFR600)
            {
                strScannerType = "BioMini SLIM";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.SFR700)
            {
                strScannerType = "BioMini SLIM 2";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.BMS2S)
            {
                strScannerType = "BioMini SLIM 2S";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.BMS3)
            {
                strScannerType = "BioMini SLIM 3";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.BMSS)
            {
                strScannerType = "BioMini SLIM S";
            }
            else if (ScannerType == UFS_SCANNER_TYPE.BMS2WH)
            {
                strScannerType = "BioMini SLIM2 WH";
            }
            else
            {
                strScannerType = "Error";
            }
        }

        private bool GetGetCurrentScanner(out UFScanner Scanner)
        {
            Scanner = m_ScannerManager.Scanners[lbScannerList.SelectedIndex];
            if (Scanner != null)
            {
                return true;
            }
            else
            {
                tbxMessage.AppendText("Selected Scanner is not connected\r\n");
                return false;
            }
        }

        private void GetCurrentScannerSettings()
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            // Unit of timeout is millisecond
            cbTimeout.SelectedIndex = Scanner.Timeout / 1000;

            nudBrightness.Minimum = 0;
            nudBrightness.Maximum = 255;
            nudBrightness.Value = Scanner.Brightness;

            nudSensitivity.Minimum = 0;
            nudSensitivity.Maximum = 7;
            nudSensitivity.Value = Scanner.Sensitivity;

            cbDetectCore.Checked = Scanner.DetectCore;

            cbFakeLevel.SelectedIndex = Scanner.DetectFake;
        }

        private void GetMatcherSettings(UFMatcher Matcher)
        {
            // Security level ranges from 1 to 7
            cbSecurityLevel.SelectedIndex = Matcher.SecurityLevel - 1;

            cbFastMode.Checked = Matcher.FastMode;
        }

        private void DrawCapturedImage(UFScanner Scanner)
        {
            Graphics g = pbImageFrame.CreateGraphics();
            Rectangle rect = new Rectangle(0, 0, pbImageFrame.Width, pbImageFrame.Height);
            try
            {
                // 1. DrawCaptureImageBuffer
                Scanner.DrawCaptureImageBuffer(g, rect, cbDetectCore.Checked);

                // 2. GetCaptureImageBuffer
                //Bitmap bitmap;
                //int Resolution;
                //Scanner.GetCaptureImageBuffer(out bitmap, out Resolution);
                //pbImageFrame.Image = bitmap;
            }
            finally
            {
                g.Dispose();
            }
        }
        //=========================================================================//

        //=========================================================================//
        private void lbScannerList_SelectedValueChanged(object sender, EventArgs e)
        {
            GetCurrentScannerSettings();
        }

        private void cbTimeout_SelectedIndexChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            // Unit of timeout is millisecond
            Scanner.Timeout = cbTimeout.SelectedIndex * 1000;
        }

        private void nudBrightness_ValueChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            Scanner.Brightness = (int)nudBrightness.Value;
        }

        private void nudSensitivity_ValueChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            Scanner.Sensitivity = (int)nudSensitivity.Value;
        }

        private void cbDetectCore_CheckedChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            Scanner.DetectCore = cbDetectCore.Checked;
        }

        private void cbSecurityLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_Matcher != null)
            {
                // Security level ranges from 1 to 7
                m_Matcher.SecurityLevel = cbSecurityLevel.SelectedIndex + 1;
            }
        }

        private void cbScanTemplateType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_template_num > 0 && m_nType != cbScanTemplateType.SelectedIndex)
            {
                tbxMessage.AppendText("It is not allowed to mix template format \r\nPlease remove all templates if you want to use other template format\r\n");
                cbScanTemplateType.SelectedIndex = m_nType;
                return;
            }

            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner)) return;
            m_nType = cbScanTemplateType.SelectedIndex;
            Scanner.nTemplateType = fGetTemplateType();
        }

        private void cbFastMode_CheckedChanged(object sender, EventArgs e)
        {
            if (m_Matcher != null)
            {
                m_Matcher.FastMode = cbFastMode.Checked;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbxMessage.Clear();
        }
        //=========================================================================//

        //=========================================================================//
        private void UpdateScannerList()
        {
            int nScannerNumber;

            nScannerNumber = m_ScannerManager.Scanners.Count;

            lbScannerList.Items.Clear();

            for (int i = 0; i < nScannerNumber; i++)
            {
                UFScanner Scanner;
                UFS_SCANNER_TYPE ScannerType;
                string strScannerType;
                string strID;
                string str_tmp;

                Scanner = m_ScannerManager.Scanners[i];

                tbxMessage.AppendText("Scanner " + i + " serial: " + Scanner.Serial + "\r\n");

                ScannerType = Scanner.ScannerType;
                strID = Scanner.ID;
                GetScannerTypeString(ScannerType, out strScannerType);

                Scanner.CaptureEvent += new UFS_CAPTURE_PROC(CaptureEvent);

                str_tmp = i + ": " + strScannerType + " " + strID;
                lbScannerList.Items.Add(str_tmp);
            }

            if (nScannerNumber > 0)
            {
                lbScannerList.SetSelected(0, true);
                GetCurrentScannerSettings();
            }
        }

        public void ScannerEvent(object sender, UFScannerManagerScannerEventArgs e)
        {
            if (e.SensorOn)
            {
                UpdateScannerList();
            }
            else
            {
                UpdateScannerList();
            }
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            Nic.SessionTransactionId = Nic.GenerateTransactionId();
            //=========================================================================//
            // Initilize scanners
            //=========================================================================//
            UFS_STATUS ufs_res;
            int nScannerNumber;

            Cursor.Current = Cursors.WaitCursor;
            ufs_res = m_ScannerManager.Init();
            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText("UFScanner Init: OK\r\n");
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner Init: " + m_strError + "\r\n");
                Cursor.Current = this.Cursor;
                return;
            }

            m_ScannerManager.ScannerEvent += new UFS_SCANNER_PROC(ScannerEvent);

            nScannerNumber = m_ScannerManager.Scanners.Count;
            tbxMessage.AppendText("UFScanner GetScannerNumber: " + nScannerNumber + "\r\n");

            UpdateScannerList();

            cbScanTemplateType.SelectedIndex = 0;
            m_nType = 0;


            Cursor.Current = this.Cursor;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UFS_STATUS ufs_res;

            Cursor.Current = Cursors.WaitCursor;
            ufs_res = m_ScannerManager.Update();
            Cursor.Current = this.Cursor;

            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText("UFScanner Update: OK\r\n");
                UpdateScannerList();
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner Update: " + m_strError + "\r\n");
            }
        }

        private void btnUninit_Click(object sender, EventArgs e)
        {
            //=========================================================================//
            // Uninit Scanners
            //=========================================================================//
            UFS_STATUS ufs_res;

            Cursor.Current = Cursors.WaitCursor;
            ufs_res = m_ScannerManager.Uninit();
            Cursor.Current = this.Cursor;
            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText("UFScanner Uninit: OK\r\n");
                m_ScannerManager.ScannerEvent -= ScannerEvent;
                lbScannerList.Items.Clear();
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner Uninit: " + m_strError + "\r\n");
            }

            pbImageFrame.Image = null;
            //=========================================================================//
        }

        private delegate void _UpdatePictureBox(PictureBox pbox, Bitmap image);

        public void UpdatePictureBox(PictureBox pbox, Image image)
        {
            if (pbox.InvokeRequired)
            {
                _UpdatePictureBox del = new _UpdatePictureBox(UpdatePictureBox);
                // Call the function in the correct thread
                BeginInvoke(del, new object[] { pbox, image });
            }
            else
            {
                // We are in the correct thread, so assign the image
                pbox.Image = image;
                //System.Threading.Thread.Sleep(100);
            }
        }

        public Bitmap m_LFDImg;
        public bool isPreview;
        public int CaptureEvent(object sender, UFScannerCaptureEventArgs e)
        {
            int lfdScore;
            // We cannot use pbImageFrame.Image directly from the different thread,
            // so we use UpdatePictureBox() to update PictureBox indirectly
            UFScanner temp = (UFScanner)sender;
            if (temp.DetectFake > 0 && isPreview == false)
            {
                temp.GetLFDScore(e.ImageFrame, out lfdScore);
                if (this.tbxMessage.InvokeRequired)
                {
                    this.tbxMessage.Invoke(new MethodInvoker(delegate ()
                    {
                        tbxMessage.AppendText("SDK LFD score : " + lfdScore + "\r\n");
                    }));
                }
                else
                {
                    this.tbxMessage.AppendText("SDK LFD score : " + lfdScore + "\r\n");
                }
            }

            UpdatePictureBox(pbImageFrame, e.ImageFrame);
            //MessageBox.Show("Enroll UI is not supported."+ sender.ToString());
            if (e.FingerOn)
            {
                m_LFDImg = e.ImageFrame;
            }

            return 1;
        }
        //Modify by Wajeeh
        private void btnStartCapturing_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            isPreview = true;
            ufs_res = Scanner.StartCapturing();
            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText($"UFScanner StartCapturing: OK (Selected Finger: {cbFingerIndex.Text})\r\n");
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner StartCapturing: " + m_strError + "\r\n");
            }
        }


        private void btnAutoCapture_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            isPreview = false;
            ufs_res = Scanner.StartAutoCapture();
            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText($"UFScanner StartAutoCapture: OK (Selected Finger: {cbFingerIndex.Text})\r\n");
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner StartAutoCapture: " + m_strError + "\r\n");
            }
        }
        //Modify by Wajeeh
        private void btnAbortCapturing_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            ufs_res = Scanner.AbortCapturing();
            if (ufs_res == UFS_STATUS.OK)
            {
                //if (m_LFDImg != null && Scanner.DetectFake > 0)
                //{
                //    int nScore;
                //    ufs_res = Scanner.GetLFDScore(m_LFDImg, out nScore);
                //    tbxMessage.AppendText("UFScanner GetLFDScore: " + ufs_res.ToString() + " Score : " + nScore.ToString() + "\r\n");
                //}
                tbxMessage.AppendText("UFScanner AbortCapturing: OK\r\n");
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner AbortCapturing: " + m_strError + "\r\n");
            }
            isPreview = false;
        }
        public static byte[] BitmapToByteArray(Bitmap bitmap)
        {

            BitmapData bmpdata = null;

            try
            {
                bmpdata = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
                int numbytes = bmpdata.Stride * bitmap.Height;
                byte[] bytedata = new byte[numbytes];
                IntPtr ptr = bmpdata.Scan0;

                Marshal.Copy(ptr, bytedata, 0, numbytes);

                return bytedata;
            }
            finally
            {
                if (bmpdata != null)
                    bitmap.UnlockBits(bmpdata);
            }

        }


        private void btnCaptureSingle_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            ufs_res = Scanner.CaptureSingleImage();
            Cursor.Current = this.Cursor;

            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText("UFScanner CaptureSingleImage: OK\r\n");
                // LFD score �� ǥ���Ѵ�.
                if (Scanner.LfdScore > 0)
                {
                    tbxMessage.AppendText("LFD score : " + Scanner.LfdScore + "\r\n");
                }
                DrawCapturedImage(Scanner);

                Bitmap _PreviewBM;
                int _PreviewResolution;

                ufs_res = Scanner.GetCaptureImageBuffer(out _PreviewBM, out _PreviewResolution);
                if (ufs_res == UFS_STATUS.OK)
                {
                    if (_PreviewBM != null)
                    {

                        byte[] _Preview = BitmapToByteArray(_PreviewBM);
                        int _PreviewWidth = _PreviewBM.Width;
                        int _PreviewHeight = _PreviewBM.Height;
                        if (_PreviewWidth > 0 && _PreviewHeight > 0)
                        {

                            Scanner.FPQualityMode = (int)UFS_NQS_MODE.NFIQ;

                            int _PreviewQuality;
                            Scanner.GetFPQuality(_Preview, _PreviewWidth, _PreviewHeight, out _PreviewQuality);

                            tbxMessage.AppendText("UFScanner imageQuality: " + _PreviewQuality + "\r\n");
                        }
                    }
                }
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner CaptureSingleImage: " + m_strError + "\r\n");
            }
        }

        private void btnExtract_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            Scanner.TemplateSize = MAX_TEMPLATE_SIZE;
            Scanner.DetectCore = cbDetectCore.Checked;

            byte[] Template = new byte[MAX_TEMPLATE_SIZE];
            int TemplateSize;
            int EnrollQuality;

            Cursor.Current = Cursors.WaitCursor;
            ufs_res = Scanner.ExtractEx(MAX_TEMPLATE_SIZE, Template, out TemplateSize, out EnrollQuality);
            Cursor.Current = this.Cursor;

            if (ufs_res == UFS_STATUS.OK)
            {
                tbxMessage.AppendText("UFScanner ExtractEx:OK(Q:{0},Len\r\n");
                tbxMessage.AppendText(String.Format("Template Size({0}), Quailty({1})\r\n", TemplateSize, EnrollQuality));
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner ExtractEx: " + m_strError + "\r\n");
            }
            DrawCapturedImage(Scanner);
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            int EnrollQuality;
            int EnrollMode;
            int template_enrolled = 0;
            bool fingeron;

            const int nFingersToEnroll = 10;
            const int nTemplatesPerFinger = 2;

           



            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            if (cbEnrollUI.Checked)
            {
                bool bHasData = false;

                // to set template size
                Scanner.TemplateSize = MAX_TEMPLATE_SIZE;

                int sizeOfUFBufs = 0, sizeOfISOBufs = 0;
                for (int i = 0; i < 20; i++)
                {
                    sizeOfUFBufs += m_pUFTemplateBufSize[i];
                    sizeOfISOBufs += m_pISOTemplateBufSize[i];
                    if (m_pUFTemplateBufSize[i] != 0 && m_pISOTemplateBufSize[i] != 0)
                    {
                        bHasData = true;
                    }
                }
                if (sizeOfUFBufs >= MAX_TEMPLATE_SIZE * 20 || sizeOfISOBufs >= MAX_TEMPLATE_SIZE * 20)
                {
                    bHasData = false;
                    Array.Clear(m_pUFTemplateBufSize, 0, m_pUFTemplateBufSize.Length);
                    Array.Clear(m_pISOTemplateBufSize, 0, m_pISOTemplateBufSize.Length);
                }

                int nOptions;
                Scanner.PackOptions(
                    cbSecurityLevel.SelectedIndex,
                    m_quality,
                    nFingersToEnroll,
                    nTemplatesPerFinger,
                    out nOptions);

                byte[] pUFBuf = new byte[MAX_TEMPLATE_SIZE * 20];
                int[] pUFBufSize = new int[20];
                byte[] pISOBuf = new byte[MAX_TEMPLATE_SIZE * 20];
                int[] pISOBufSize = new int[20];

                Array.Clear(pUFBuf, 0, pUFBuf.Length);
                Array.Clear(pUFBufSize, 0, pUFBufSize.Length);
                Array.Clear(pISOBuf, 0, pISOBuf.Length);
                Array.Clear(pISOBufSize, 0, pISOBufSize.Length);

                if (bHasData)
                {
                    m_pUFTemplateBuf.CopyTo(pUFBuf, 0);
                    m_pUFTemplateBufSize.CopyTo(pUFBufSize, 0);
                    m_pISOTemplateBuf.CopyTo(pISOBuf, 0);
                    m_pISOTemplateBufSize.CopyTo(pISOBufSize, 0);
                }

                UFS_STATUS nRet = Scanner.EnrollUI(cbTimeout.SelectedIndex, nOptions, pUFBuf, pUFBufSize, pISOBuf, pISOBufSize, null);

                Array.Clear(m_pUFTemplateBuf, 0, m_pUFTemplateBuf.Length);
                Array.Clear(m_pUFTemplateBufSize, 0, m_pUFTemplateBufSize.Length);
                Array.Clear(m_pISOTemplateBuf, 0, m_pISOTemplateBuf.Length);
                Array.Clear(m_pISOTemplateBufSize, 0, m_pISOTemplateBufSize.Length);

                pUFBuf.CopyTo(m_pUFTemplateBuf, 0);
                pUFBufSize.CopyTo(m_pUFTemplateBufSize, 0);
                pISOBuf.CopyTo(m_pISOTemplateBuf, 0);
                pISOBufSize.CopyTo(m_pISOTemplateBufSize, 0);

                if (nRet == UFS_STATUS.OK || nRet == UFS_STATUS.ERROR) return;
            }

            Scanner.nTemplateType = fGetTemplateType();

            EnrollMode = rbtnOneTemplateAdvanced.Checked ? 1 : 2;

            Biomini_UserInfo udlg = new Biomini_UserInfo();

            //Wajeeh
           
            udlg.FingerIndex = m_nFingerIndex; // Pass the finger index to the dialog
                                               //Wajeeh

            tbxMessage.AppendText("Input user data\r\n");

            if (udlg.ShowDialog(this) != DialogResult.OK)
            {
                tbxMessage.AppendText("User data input is cancelled by user\r\n");
                return;
            }

            Refresh();

            //Enroll Template with Non-Advanced-Extraction   
            if (rbtnOneTemplateNormal.Checked == true || rbtnOneTemplateNormal2.Checked == true)
            {
                Scanner.ClearCaptureImageBuffer();
                tbxMessage.AppendText("Place Finger\r\n");

                while (true)
                {
                    ufs_res = Scanner.CaptureSingleImage();
                    if (ufs_res != UFS_STATUS.OK)
                    {
                        UFScanner.GetErrorString(ufs_res, out m_strError);
                        tbxMessage.AppendText("UFScanner CaptureSingleImage: " + m_strError + "\r\n");
                        return;
                    }

                    if (m_template_num + 1 == MAX_TEMPLATE_NUM)
                    {
                        tbxMessage.AppendText("Template memory is full\r\n");
                        return;
                    }

                    if (template_enrolled == 0)
                        ufs_res = Scanner.ExtractEx(MAX_TEMPLATE_SIZE, m_template1[m_template_num], out m_template_size1[m_template_num], out EnrollQuality);
                    else
                        ufs_res = Scanner.ExtractEx(MAX_TEMPLATE_SIZE, m_template2[m_template_num], out m_template_size2[m_template_num], out EnrollQuality);

                    DrawCapturedImage(Scanner);

                    if (ufs_res == UFS_STATUS.OK)
                    {
                        if (EnrollQuality < m_quality)
                        {
                            tbxMessage.AppendText("Too low quality [Q:" + EnrollQuality + "]\r\n");
                        }
                        else
                        {
                            m_UserID[m_template_num] = udlg.UserID;
                            template_enrolled++;
                            tbxMessage.AppendText("Enrollment success (No." + m_template_num + ") [Q:" + EnrollQuality + "]\r\n");

                            if (rbtnOneTemplateNormal.Checked == true)
                            {
                                m_template_num++;
                                UpdateFingerDataList();
                                break;
                            }
                            else if (rbtnOneTemplateNormal2.Checked == true && template_enrolled == 2)
                            {
                                m_template_num++;
                                UpdateFingerDataList();
                                break;
                            }
                            else
                            {
                                tbxMessage.AppendText("Remove finger\r\n");
                                while (true)
                                {
                                    fingeron = Scanner.IsFingerOn;
                                    if (fingeron == false)
                                    {
                                        tbxMessage.AppendText("Place a finger\r\n");
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        UFScanner.GetErrorString(ufs_res, out m_strError);
                        tbxMessage.AppendText("UFScanner Extract: " + m_strError + "\r\n");
                    }

                }
            }
            //Enroll with Advanced-Extraction
            else
            {
                Biomini_Enroll dlg = new Biomini_Enroll();

                dlg.hScanner = Scanner;
             //   dlg.UserID = udlg.UserID;
                dlg.OutputNum = EnrollMode;
                dlg.Quality = m_quality;

                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    tbxMessage.AppendText("Fingerprint enrollment is cancelled by user\r\n");
                    return;
                }

                if (dlg.EnrollTemplateOutputSize[0] != 0)
                {
                    if (m_template_num + 1 == MAX_TEMPLATE_NUM)
                    {
                        tbxMessage.AppendText("Template memory is full\r\n");
                    }
                    else
                    {
                        //Enroll 1-Template
                        if (EnrollMode == 1)
                        {
                            System.Array.Copy(dlg.EnrollTemplateOutput[0], 0, m_template1[m_template_num], 0, dlg.EnrollTemplateOutputSize[0]);
                            m_template_size1[m_template_num] = dlg.EnrollTemplateOutputSize[0];
                            m_UserID[m_template_num] = udlg.UserID;
                        }
                        //Enroll 2-Template
                        else
                        {
                            System.Array.Copy(dlg.EnrollTemplateOutput[0], 0, m_template1[m_template_num], 0, dlg.EnrollTemplateOutputSize[0]);
                            m_template_size1[m_template_num] = dlg.EnrollTemplateOutputSize[0];
                            System.Array.Copy(dlg.EnrollTemplateOutput[1], 0, m_template2[m_template_num], 0, dlg.EnrollTemplateOutputSize[1]);
                            m_template_size2[m_template_num] = dlg.EnrollTemplateOutputSize[1];
                            m_UserID[m_template_num] = udlg.UserID;
                        }

                        tbxMessage.AppendText("Enrollment is succeed (No." + m_template_num + ")\r\n");
                        m_template_num++;
                    }
                    UpdateFingerDataList();
                }
                else
                {
                    tbxMessage.AppendText("Enrollment is failed\r\n");
                }

                Scanner.Timeout = cbTimeout.SelectedIndex * 1000;
            }

        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            UFM_STATUS ufm_res;
            byte[] Template = new byte[MAX_TEMPLATE_SIZE];
            int TemplateSize;
            int EnrollQuality;
            bool VerifySucceed;
            int Serial;

            const int nFingersToEnroll = 10;
            const int nTemplatesPerFinger = 2;

            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            if (cbEnrollUI.Checked)
            {
                // Set Option Parameters
                int nOptions;
                Scanner.PackOptions(
                    cbSecurityLevel.SelectedIndex,
                    m_quality,
                    nFingersToEnroll,
                    nTemplatesPerFinger,
                    out nOptions);

                int nFingerIndex = -1;
                UFS_STATUS nRet = UFS_STATUS.ERROR;
                switch (m_nType)
                {
                    case 0:
                        nRet = Scanner.VerifyUI(cbTimeout.SelectedIndex, nOptions, 2001, m_pUFTemplateBuf, m_pUFTemplateBufSize, null, out nFingerIndex);
                        break;
                    case 1:
                        nRet = Scanner.VerifyUI(cbTimeout.SelectedIndex, nOptions, 2002, m_pISOTemplateBuf, m_pISOTemplateBufSize, null, out nFingerIndex);
                        break;
                }

                if (nRet == UFS_STATUS.OK || nRet == UFS_STATUS.ERROR) return;
            }

            if (lvFingerDataList.SelectedIndices.Count == 0)
            {
                tbxMessage.AppendText("Select data\r\n");
                return;
            }
            else
            {
                Serial = Convert.ToInt32(lvFingerDataList.SelectedItems[0].SubItems[FINGERDATA_COL_SERIAL].Text);
            }

            tbxMessage.AppendText("Verify with serial: " + Serial + "\r\n");

            Scanner.ClearCaptureImageBuffer();

            tbxMessage.AppendText("Place Finger\r\n");

            ufs_res = Scanner.CaptureSingleImage();
            if (ufs_res != UFS_STATUS.OK)
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner CaptureSingleImage: " + m_strError + "\r\n");
                return;
            }

            Scanner.nTemplateType = fGetTemplateType();

            ufs_res = Scanner.ExtractEx(MAX_TEMPLATE_SIZE, Template, out TemplateSize, out EnrollQuality);
            if (ufs_res == UFS_STATUS.OK)
            {
                DrawCapturedImage(Scanner);
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner ExtractEx: " + m_strError + "\r\n");
                return;
            }

            m_Matcher.nTemplateType = fGetTemplateType();
            ufm_res = m_Matcher.Verify(Template, TemplateSize, m_template1[Serial], m_template_size1[Serial], out VerifySucceed);
            if (ufm_res != UFM_STATUS.OK)
            {
                UFMatcher.GetErrorString(ufm_res, out m_strError);
                tbxMessage.AppendText("UFMatcher Verify: " + m_strError + "\r\n");
                return;
            }

            if (VerifySucceed)
            {
                tbxMessage.AppendText("Verification succeed (Serial." + Serial + ") (ID." + m_UserID[Serial] + ")\r\n");
            }
            else
            {
                if (m_template_size2[Serial] != 0)
                {
                    ufm_res = m_Matcher.Verify(Template, TemplateSize, m_template2[Serial], m_template_size2[Serial], out VerifySucceed);
                    if (ufm_res != UFM_STATUS.OK)
                    {
                        UFMatcher.GetErrorString(ufm_res, out m_strError);
                        tbxMessage.AppendText("UFMatcher Verify: " + m_strError + "\r\n");
                        return;
                    }

                    if (VerifySucceed)
                    {
                        tbxMessage.AppendText("Verification succeed (Serial." + Serial + ") (ID." + m_UserID[Serial] + ")\r\n");
                    }
                    else
                    {
                        tbxMessage.AppendText("Verification failed\r\n");
                    }
                }
                else
                {
                    tbxMessage.AppendText("Verification failed\r\n");
                }
            }
        }

        private void btnIdentify_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            UFM_STATUS ufm_res;
            byte[] Template = new byte[MAX_TEMPLATE_SIZE];
            int TemplateSize;
            int EnrollQuality;
            int MatchIndex;
            byte[][] template_all;
            int[] templateSize_all;
            int[] nindex;
            int i, j = 0, nMaxTemplateNum = 0;

            template_all = new byte[MAX_TEMPLATE_NUM * 2][];
            templateSize_all = new int[MAX_TEMPLATE_NUM * 2];
            nindex = new int[MAX_TEMPLATE_NUM * 2];

            for (i = 0; i < m_template_num * 2; i++)
            {
                template_all[i] = new byte[MAX_TEMPLATE_SIZE];
                templateSize_all[i] = 0;
            }

            for (i = 0; i < m_template_num * 2; i++)
            {

                if (i < m_template_num)
                {
                    if (m_template_size1[i] != 0)
                    {
                        System.Array.Copy(m_template1[i], 0, template_all[j], 0, m_template_size1[i]);
                        templateSize_all[j] = m_template_size1[i];
                        nindex[j] = i;
                        j++;
                    }
                }
                else
                {
                    if (m_template_size2[i - m_template_num] != 0)
                    {
                        System.Array.Copy(m_template2[i - m_template_num], 0, template_all[j], 0, m_template_size2[i - m_template_num]);
                        templateSize_all[j] = m_template_size2[i - m_template_num];
                        nindex[j] = i - m_template_num;
                        j++;
                    }
                }
            }

            nMaxTemplateNum = j;

            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            Scanner.ClearCaptureImageBuffer();

            tbxMessage.AppendText("Place Finger\r\n");

            ufs_res = Scanner.CaptureSingleImage();
            if (ufs_res != UFS_STATUS.OK)
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner CaptureSingleImage: " + m_strError + "\r\n");
                return;
            }

            Scanner.nTemplateType = fGetTemplateType();

            ufs_res = Scanner.ExtractEx(MAX_TEMPLATE_SIZE, Template, out TemplateSize, out EnrollQuality);
            if (ufs_res == UFS_STATUS.OK)
            {
                DrawCapturedImage(Scanner);
            }
            else
            {
                UFScanner.GetErrorString(ufs_res, out m_strError);
                tbxMessage.AppendText("UFScanner ExtractEx: " + m_strError + "\r\n");
                return;
            }

            m_Matcher.nTemplateType = fGetTemplateType();


            Cursor.Current = Cursors.WaitCursor;
            //*
            ufm_res = m_Matcher.Identify(Template, TemplateSize, template_all, templateSize_all, nMaxTemplateNum, 5000, out MatchIndex);
            //ufm_res = m_Matcher.IdentifyMT(Template, TemplateSize, template_all, templateSize_all, nMaxTemplateNum, 5000, out MatchIndex);
            /*/
			{
				byte[,] Template2 = new byte[m_template_num, MAX_TEMPLATE_SIZE];
				int i, j;
				for (j = 0; j < m_template_num; j++) {
					for (i = 0; i < m_template_size[j]; i++) {
						Template2[j,i] = m_template[j][i];
					}
				}
				ufm_res = m_Matcher.Identify(Template, TemplateSize, m_template, m_template_size, m_template_num, 5000, out MatchIndex);
			}
			//*/
            Cursor.Current = this.Cursor;
            if (ufm_res != UFM_STATUS.OK)
            {
                UFMatcher.GetErrorString(ufm_res, out m_strError);
                tbxMessage.AppendText("UFMatcher Identify: " + m_strError + "\r\n");
                return;
            }

            if (MatchIndex != -1)
            {
                tbxMessage.AppendText("Identification succeed (Match Index." + MatchIndex + ") (Match Serial." + nindex[MatchIndex] % nMaxTemplateNum + ") (ID." + m_UserID[nindex[MatchIndex]] + ")\r\n");
            }
            else
            {
                tbxMessage.AppendText("Identification failed\r\n");
            }
        }

        private void btnSaveTemplate_Click(object sender, EventArgs e)
        {
            int Serial;

            if (lvFingerDataList.SelectedIndices.Count == 0)
            {
                tbxMessage.AppendText("Select data\r\n");
                return;
            }
            else
            {
                Serial = Convert.ToInt32(lvFingerDataList.SelectedItems[0].SubItems[FINGERDATA_COL_SERIAL].Text);
            }

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Template files (*.tmp)|*.tmp";
            dlg.DefaultExt = "tmp";
            if (dlg.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using (FileStream fs = File.Create(dlg.FileName))
            {
                fs.Write(m_template1[Serial], 0, m_template_size1[Serial]);
                fs.Close();
            }

            if (m_template_size2[Serial] != 0)
            {
                dlg.Filter = "Template files (*.tmp)|*.tmp";
                dlg.DefaultExt = "tmp";
                if (dlg.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                using (FileStream fs = File.Create(dlg.FileName))
                {
                    fs.Write(m_template2[Serial], 0, m_template_size2[Serial]);
                    fs.Close();
                }
            }

            tbxMessage.AppendText("Selected template is saved\r\n");
        }

        private void DisplayApiResponse(string responseContent, bool isSuccess)
        {
            try
            {
                // Parse the JSON response
                var responseObject = JsonConvert.DeserializeObject<dynamic>(responseContent);

                // Extract only success and message fields
                bool success = responseObject.success;
                string message = responseObject.message;

                tbxMessage.AppendText($"=== API RESPONSE ===\r\n");
                tbxMessage.AppendText($"Success: {success}\r\n");
                tbxMessage.AppendText($"Message: {message}\r\n");
                tbxMessage.AppendText($"====================\r\n");
            }
            catch (Exception ex)
            {
                // If JSON parsing fails, show raw response
                tbxMessage.AppendText($"=== API RESPONSE (RAW) ===\r\n");
                tbxMessage.AppendText($"Raw Response:\r\n{responseContent}\r\n");
                tbxMessage.AppendText($"====================\r\n");
            }
        }

        private async Task<string> SendDataToAPI(object jsonObject)
        {
            try
            {
                string json = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);

                tbxMessage.AppendText($"Sending JSON to API:\r\n{json}\r\n");
                tbxMessage.AppendText("Waiting for API response...\r\n");

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync("http://10.10.10.200:1234/api/NADRA/process", content);

                    string responseContent = await response.Content.ReadAsStringAsync();

                    // Parse and display the API response
                    DisplayApiResponse(responseContent, response.IsSuccessStatusCode);

                    if (!response.IsSuccessStatusCode)
                    {
                        tbxMessage.AppendText($"API returned status code: {response.StatusCode}\r\n");
                    }

                    return responseContent; // Return the response content
                }
            }
            catch (Exception ex)
            {
                tbxMessage.AppendText($"Error sending data to API: {ex.Message}\r\n");
                return null;
            }
        }
        private async void btnSaveImage_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;

            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            // Get the image data
            Bitmap image = null;
            int resolution = 0;
            Scanner.GetCaptureImageBuffer(out image, out resolution);

            // Convert image to Base64 string
            string base64String;
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                byte[] imageBytes = ms.ToArray();
                base64String = Convert.ToBase64String(imageBytes);
            }

            // Map finger index to the required format
            string[] fingerNames = {
        "RIGHT_THUMB", "RIGHT_INDEX", "RIGHT_MIDDLE", "RIGHT_RING", "RIGHT_LITTLE",
        "LEFT_THUMB", "LEFT_INDEX", "LEFT_MIDDLE", "LEFT_RING", "LEFT_LITTLE"
    };
            string formattedFingerIndex = fingerNames[m_nFingerIndex];

            // Create the complete JSON object with all required fields
            var jsonObject = new
            {
                sessionId = "", // null as required
                franchiseeId = "6159", // hardcoded
                transactionId = Nic.SessionTransactionId, // from session
                citizenContactNumber = this.contactnumber, // from session
                citizenNumber = this.nicNumber, // from session
                fingerIndex = formattedFingerIndex, // from current form
                templateType = "RAW_IMAGE",
                fingerTemplate = base64String, // from current form (base64 image)
                areaName = this.areaName, // from session
                clientBranchId = "123456",
                clientMachineIdentifier = Nic.SessionMachineIdentifier, // from session
                clientSessionId = Nic.SessionClientSessionId, // from session
                clientTimeStamp = Nic.SessionClientTimeStamp // from session
            };

            // Save to SQL Server - ApiRequests table
            int requestId = 0; // To store the inserted request ID
            try
            {
                string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Save to ApiRequests table with all individual fields and get the RequestId
                    string sql = @"INSERT INTO ApiRequests 
                (sessionId, franchiseeId, transactionId, citizenContactNumber, 
                 citizenNumber, fingerIndex, templateType, fingerTemplate, 
                 areaName, clientBranchId, clientMachineIdentifier, 
                 clientSessionId, clientTimeStamp) 
                OUTPUT INSERTED.Id
                VALUES (@sessionId, @franchiseeId, @transactionId, @citizenContactNumber,
                        @citizenNumber, @fingerIndex, @templateType, @fingerTemplate,
                        @areaName, @clientBranchId, @clientMachineIdentifier,
                        @clientSessionId, @clientTimeStamp)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.Add("@sessionId", SqlDbType.NVarChar, 100).Value = UserSession.SessionId.ToString();
                        command.Parameters.Add("@franchiseeId", SqlDbType.NVarChar, 10).Value = "6159";
                        command.Parameters.Add("@transactionId", SqlDbType.NVarChar, 50).Value = Nic.SessionTransactionId;
                        command.Parameters.Add("@citizenContactNumber", SqlDbType.NVarChar, 15).Value = this.contactnumber;
                        command.Parameters.Add("@citizenNumber", SqlDbType.NVarChar, 13).Value = this.nicNumber;
                        command.Parameters.Add("@fingerIndex", SqlDbType.NVarChar, 50).Value = formattedFingerIndex;
                        command.Parameters.Add("@templateType", SqlDbType.NVarChar, 50).Value = "RAW_IMAGE";
                        command.Parameters.Add("@fingerTemplate", SqlDbType.NVarChar).Value = base64String;
                        command.Parameters.Add("@areaName", SqlDbType.NVarChar, 100).Value = this.areaName;
                        command.Parameters.Add("@clientBranchId", SqlDbType.NVarChar, 50).Value = "123456";
                        command.Parameters.Add("@clientMachineIdentifier", SqlDbType.NVarChar, 100).Value = Nic.SessionMachineIdentifier;
                        command.Parameters.Add("@clientSessionId", SqlDbType.NVarChar, 50).Value = Nic.SessionClientSessionId;
                        command.Parameters.Add("@clientTimeStamp", SqlDbType.NVarChar, 20).Value = Nic.SessionClientTimeStamp;

                        // Get the inserted RequestId
                        requestId = (int)command.ExecuteScalar();

                        if (requestId > 0)
                        {
                            tbxMessage.AppendText($"API request data successfully saved to database. RequestId: {requestId}\r\n");

                            // Send data to API and get the response
                            string apiResponse = await SendDataToAPI(jsonObject);

                            // Save the API response to ApiResponses table
                            if (!string.IsNullOrEmpty(apiResponse))
                            {
                                SaveApiResponse(requestId, apiResponse);
                            }
                        }
                        else
                        {
                            tbxMessage.AppendText("Failed to save API request data to database\r\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                tbxMessage.AppendText("Error saving API request data to database: " + ex.Message + "\r\n");
            }
        }

        private void SaveApiResponse(int requestId, string responseBody)
        {
            try
            {
                string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"INSERT INTO ApiResponses (RequestId, ResponseBody) 
                          VALUES (@RequestId, @ResponseBody)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;
                        command.Parameters.Add("@ResponseBody", SqlDbType.NVarChar, -1).Value = responseBody; // -1 for MAX

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            tbxMessage.AppendText($"API response successfully saved to database for RequestId: {requestId}\r\n");
                        }
                        else
                        {
                            tbxMessage.AppendText("Failed to save API response to database\r\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                tbxMessage.AppendText("Error saving API response to database: " + ex.Message + "\r\n");
            }
        }
        private void DisplayJsonInMessageBox(object jsonObject)
        {
            try
            {
                string json = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);
                tbxMessage.AppendText($"=== JSON DATA ===\r\n{json}\r\n=================\r\n");
            }
            catch (Exception ex)
            {
                tbxMessage.AppendText($"Error displaying JSON: {ex.Message}\r\n");
            }
        }
        private void btnUpdateTemplate_Click(object sender, EventArgs e)
        {
            UFScanner Scanner;
            UFS_STATUS ufs_res;
            byte[] Template = new byte[MAX_TEMPLATE_SIZE];
            int TemplateSize;
            int EnrollQuality;
            int EnrollMode;
            int Serial;
            int template_enrolled = 0;
            bool fingeron;

            if (lvFingerDataList.SelectedIndices.Count == 0)
            {
                tbxMessage.AppendText("Select data\r\n");
                return;
            }
            else
            {
                Serial = Convert.ToInt32(lvFingerDataList.SelectedItems[0].SubItems[FINGERDATA_COL_SERIAL].Text);
            }

            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            Scanner.nTemplateType = fGetTemplateType();

            EnrollMode = rbtnOneTemplateAdvanced.Checked ? 1 : 2;

            //Update Template with Non-Advanced-Extraction   
            if (rbtnOneTemplateNormal.Checked == true || rbtnOneTemplateNormal2.Checked == true)
            {
                Scanner.ClearCaptureImageBuffer();
                tbxMessage.AppendText("Place Finger\r\n");

                while (true)
                {
                    ufs_res = Scanner.CaptureSingleImage();
                    if (ufs_res != UFS_STATUS.OK)
                    {
                        UFScanner.GetErrorString(ufs_res, out m_strError);
                        tbxMessage.AppendText("UFScanner CaptureSingleImage: " + m_strError + "\r\n");
                        return;
                    }

                    ufs_res = Scanner.ExtractEx(MAX_TEMPLATE_SIZE, Template, out TemplateSize, out EnrollQuality);
                    DrawCapturedImage(Scanner);

                    if (ufs_res == UFS_STATUS.OK)
                    {
                        if (EnrollQuality < m_quality)
                        {
                            tbxMessage.AppendText("Too low quality [Q:" + EnrollQuality + "]\r\n");
                        }
                        else
                        {
                            if (rbtnOneTemplateNormal.Checked == true)
                            {
                                System.Array.Clear(m_template2[Serial], 0, MAX_TEMPLATE_SIZE);
                                m_template_size2[Serial] = 0;

                                System.Array.Clear(m_template1[Serial], 0, MAX_TEMPLATE_SIZE);
                                System.Array.Copy(Template, 0, m_template1[Serial], 0, TemplateSize);
                                m_template_size1[Serial] = TemplateSize;

                                tbxMessage.AppendText("Update success (Serial." + Serial + ") [Q:" + EnrollQuality + "]\r\n");

                                UpdateFingerDataList();
                                break;
                            }
                            else if (rbtnOneTemplateNormal2.Checked == true && template_enrolled == 1)
                            {
                                System.Array.Clear(m_template2[Serial], 0, MAX_TEMPLATE_SIZE);
                                System.Array.Copy(Template, 0, m_template2[Serial], 0, TemplateSize);
                                m_template_size2[Serial] = TemplateSize;
                                tbxMessage.AppendText("Second template update success (Serial." + Serial + ") [Q:" + EnrollQuality + "]\r\n");

                                UpdateFingerDataList();
                                break;
                            }
                            else
                            {
                                template_enrolled++;
                                System.Array.Clear(m_template1[Serial], 0, MAX_TEMPLATE_SIZE);
                                System.Array.Copy(Template, 0, m_template1[Serial], 0, TemplateSize);
                                m_template_size1[Serial] = TemplateSize;
                                tbxMessage.AppendText("First template update success (Serial." + Serial + ") [Q:" + EnrollQuality + "]\r\n");

                                tbxMessage.AppendText("Remove finger\r\n");
                                while (true)
                                {
                                    fingeron = Scanner.IsFingerOn;
                                    if (fingeron == false)
                                    {
                                        tbxMessage.AppendText("Place a finger\r\n");
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        UFScanner.GetErrorString(ufs_res, out m_strError);
                        tbxMessage.AppendText("UFScanner Extract: " + m_strError + "\r\n");
                    }
                }
            }
            //Update with Advanced-Extraction
            else
            {
                Biomini_Enroll dlg = new Biomini_Enroll();

                dlg.hScanner = Scanner;
              //  dlg.UserID = m_UserID[Serial];
                dlg.OutputNum = EnrollMode;
                dlg.Quality = m_quality;

                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    tbxMessage.AppendText("Fingerprint update is cancelled by user\r\n");
                    return;
                }

                if (dlg.EnrollTemplateOutputSize[0] != 0)
                {
                    //Update 1-Template
                    if (EnrollMode == 1)
                    {
                        System.Array.Clear(m_template2[Serial], 0, MAX_TEMPLATE_SIZE);
                        m_template_size2[Serial] = 0;

                        System.Array.Clear(m_template1[Serial], 0, MAX_TEMPLATE_SIZE);
                        System.Array.Copy(dlg.EnrollTemplateOutput[0], 0, m_template1[Serial], 0, dlg.EnrollTemplateOutputSize[0]);
                        m_template_size1[Serial] = dlg.EnrollTemplateOutputSize[0];
                    }
                    //Update 2-Template
                    else
                    {
                        System.Array.Clear(m_template1[Serial], 0, MAX_TEMPLATE_SIZE);
                        System.Array.Copy(dlg.EnrollTemplateOutput[0], 0, m_template1[Serial], 0, dlg.EnrollTemplateOutputSize[0]);
                        m_template_size1[Serial] = dlg.EnrollTemplateOutputSize[0];
                        System.Array.Clear(m_template2[Serial], 0, MAX_TEMPLATE_SIZE);
                        System.Array.Copy(dlg.EnrollTemplateOutput[1], 0, m_template2[Serial], 0, dlg.EnrollTemplateOutputSize[1]);
                        m_template_size2[Serial] = dlg.EnrollTemplateOutputSize[1];
                    }

                    tbxMessage.AppendText("Fingerprint update is succeed (Serial." + Serial + ")\r\n");
                    UpdateFingerDataList();
                }
                else
                {
                    tbxMessage.AppendText("Fingerprint update is failed\r\n");
                }

                Scanner.Timeout = cbTimeout.SelectedIndex * 1000;
            }

        }

        private void btnDeleteTemplate_Click(object sender, EventArgs e)
        {
            int Serial;
            int i;

            if (lvFingerDataList.SelectedIndices.Count == 0)
            {
                tbxMessage.AppendText("Select data\r\n");
                return;
            }
            else
            {
                Serial = Convert.ToInt32(lvFingerDataList.SelectedItems[0].SubItems[FINGERDATA_COL_SERIAL].Text);
            }

            for (i = Serial; i < m_template_num - 1; i++)
            {
                System.Array.Clear(m_template1[i], 0, MAX_TEMPLATE_SIZE);
                System.Array.Copy(m_template1[i + 1], 0, m_template1[i], 0, m_template_size1[i + 1]);
                m_template_size1[i] = m_template_size1[i + 1];

                System.Array.Clear(m_template2[i], 0, MAX_TEMPLATE_SIZE);
                System.Array.Copy(m_template2[i + 1], 0, m_template2[i], 0, m_template_size2[i + 1]);
                m_template_size2[i] = m_template_size2[i + 1];

                m_UserID[i] = m_UserID[i + 1];
            }

            System.Array.Clear(m_template1[m_template_num - 1], 0, MAX_TEMPLATE_SIZE);
            System.Array.Clear(m_template2[m_template_num - 1], 0, MAX_TEMPLATE_SIZE);
            m_template_size1[m_template_num - 1] = 0;
            m_template_size2[m_template_num - 1] = 0;
            m_UserID[m_template_num - 1] = "";

            m_template_num--;

            UpdateFingerDataList();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            int i;
            for (i = 0; i < MAX_TEMPLATE_NUM; i++)
            {
                System.Array.Clear(m_template1[i], 0, MAX_TEMPLATE_SIZE);
                m_template_size1[i] = 0;
                System.Array.Clear(m_template2[i], 0, MAX_TEMPLATE_SIZE);
                m_template_size2[i] = 0;
                m_UserID[i] = null;
            }

            m_template_num = 0;

            UpdateFingerDataList();
        }

        private void cbQuality_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_quality = 100 - ((cbQuality.SelectedIndex + 1) * 10);
            if (cbQuality.SelectedIndex == 9)
                m_quality = 0;
        }

        private void cbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            Scanner.Language = cbLanguage.SelectedItem.ToString();
        }

        private void cbFakeLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }

            Scanner.DetectFake = cbFakeLevel.SelectedIndex;
        }

        private void cbEnDetectFakeAdvanced_CheckedChanged(object sender, EventArgs e)
        {
            UFScanner Scanner;
            int Ex_checked = 0;
            if (!GetGetCurrentScanner(out Scanner))
            {
                return;
            }
            if (cbEnDetectFakeAdvanced.Checked == true) Ex_checked = 1;
            else Ex_checked = 0;

            Scanner.LFDType = Ex_checked;
        }

        private void cbEnrollUI_CheckedChanged(object sender, EventArgs e)
        {
            if (cbEnrollUI.Checked == true)
            {
                MessageBox.Show("Enroll UI is not supported.");
                cbEnrollUI.Checked = false;
            }
        }

        //=========================================================================//
    }
}