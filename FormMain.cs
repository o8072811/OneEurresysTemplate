using System;
using System.Resources;
using System.Threading;
using System.Windows.Forms;
using log4net;
using IniParser;
using HalconDotNet;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using MCProtocolUdpLib;

/*
  此為支援一個 Euresys Grablink Full  擷取卡模板程式
  包含以下基本模組
  1. 多語言
  2. Log 
  3. Ini 
  4. Rockey License 
 */
namespace OneEuresysTemplate
{
  public delegate void ShowTextDelegate(Control control, string msg);
  public delegate void UpdateTextDelegate(ToolStripLabel toolStripLabel, string msg);

  public enum Authority
  {
    Operator,
    Engineer
  }

  public enum EqStatus
  {
    Auto,
    Detecting,
    Idle,
    Alarm,
  }

  public enum AOIResult
  {
    OK,
    NG,
    Idle,
  }


  public partial class FormMain : Form
  {
    // 多語言
    private string selectLanguage;
    private ResourceManager resourceManager;

    // Log 
    private ILog logger;

    // Ini
    private const string CONFIGPATH = "Config.ini";
    private FileIniDataParser iniParser;
    private IniParser.Model.IniData iniData;


    // Rockey key 
    private RockeyProcessor rockeyProcessor;
    private const string VERSION = "VST_ForTest";

    // Authority 
    private Authority authority;





    string _rcpFolder = "Recipe\\";
    // Euresys 
    private EuresysGrabber _euresysGrabber;



    // Display 
    private HWindow _hwin;
    ClS_MCProtocolUdpLib _mcProtoUDP;


    private int _hd1IDX;


    bool _isRunning = false;

    List<string> _curROI = new List<string>();

    Recipe _rcp = new Recipe();
    HObject _imgSrc, _EmptyObj;


    public FormMain()
    {

      InitializeComponent();
      HOperatorSet.SetSystem("clip_region", "false");
      HOperatorSet.SetSystem("border_shape_models", "false");
      HOperatorSet.SetSystem("neighborhood", 4);
      HOperatorSet.GenEmptyObj(out _EmptyObj);
      this.hswin.MouseWheel += this.hswin.HSmartWindowControl_MouseWheel;
      _hwin = hswin.HalconWindow;


      SetResult(AOIResult.Idle);
      SetStatus(EqStatus.Idle);
      _mcProtoUDP = new ClS_MCProtocolUdpLib();


      _rcp.Create();
      UpdateUI();

      try
      {

        InitLanguage();
        InitLogger();
        InitIniParser();

        // Rockey Key 
        if (iniData["Rockey"]["Enable"] == "true")
          InitRockey();



        authority = Authority.Operator;


        // KAYA Init
        if (iniData["Euresys"]["Enable"] == "true")
        {

          InitEuresys();

          toolStripBtn_Live.Enabled = true;
          toolStripBtn_Stop.Enabled = true;
          toolStripBtn_CamSetting.Enabled = true;
          toolStripBtn_SoftTrig.Enabled = true;

          //_euresysGrabber.DoGoLow += _euresysGrabber_DoGoLow;
          btnLoadImage.Visible = false;
        }
        else
        {
          btnLoadImage.Visible = true;
        }

        //double[] right = Array.ConvertAll(Properties.Settings.Default.Right.Split(','), s => Convert.ToDouble(s));
        //HDrawingObject rightROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, right[0], right[1], right[2], right[3]);
        //_roiDict.Add("Right", rightROI);
        //double[] top = Array.ConvertAll(Properties.Settings.Default.Top.Split(','), s => Convert.ToDouble(s));
        //HDrawingObject topROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, top[0], top[1], top[2], top[3]);
        //_roiDict.Add("Top", topROI);
        //double[] left = Array.ConvertAll(Properties.Settings.Default.Left.Split(','), s => Convert.ToDouble(s));
        //HDrawingObject leftROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, left[0], left[1], left[2], left[3]);
        //_roiDict.Add("Left", leftROI);
        //double[] bottom = Array.ConvertAll(Properties.Settings.Default.Bottom.Split(','), s => Convert.ToDouble(s));
        //HDrawingObject bottomROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, bottom[0], bottom[1], bottom[2], bottom[3]);
        //_roiDict.Add("Bottom", bottomROI);

        chkChipEnable.Checked = true;
        chkBaliEnable.Checked = false;


        HOperatorSet.CreateBarCodeModel(new HTuple(), new HTuple(), out _bcrHandle);

        HOperatorSet.CreateDataCode2dModel("QR Code", new HTuple(), new HTuple(), out _qrHandle);

        Communicate();


      }
      catch (Exception ex)
      {

        MessageBox.Show(ex.Message);

        Environment.Exit(0);

      }



    }


    HTuple _bcrHandle;
    HTuple _qrHandle;

    private void _euresysGrabber_DoGoLow()
    {
      BeginInvoke((Action)(() =>
      {
        SetStatus(EqStatus.Detecting);
        SetResult(AOIResult.Idle);
      }));
    }


    private void InitLanguage()
    {
      selectLanguage = Properties.Settings.Default.selected_language;
      resourceManager = new ResourceManager("OneCamBasler.Language.en", System.Reflection.Assembly.GetExecutingAssembly());
    }

    private void InitLogger()
    {
      logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
      logger.Info("Start Program");
    }

    private void InitIniParser()
    {
      iniParser = new FileIniDataParser();
      iniData = iniParser.ReadFile(CONFIGPATH);

    }

    private void InitRockey()
    {
      rockeyProcessor = new RockeyProcessor();
      rockeyProcessor.OpenRockeys();
      string programVersion = rockeyProcessor.ReadMemory(0);
      if (programVersion != VERSION)
        throw new Exception("Error : License is not correct");
    }



    private void InitEuresys()
    {
      _euresysGrabber = new EuresysGrabber();


      GrabberForm grabberForm = new GrabberForm(_euresysGrabber);

      if (grabberForm.ShowDialog() == DialogResult.OK)
      {

        int deviceIndex = grabberForm.DriverIndex;
        toolStrip_Grabber.Text = grabberForm.DeviceName;
        grabberForm.Dispose();
        _euresysGrabber.CameraFrameReadyForDisplay += MainForm_CameraFrameReadyForDisplay;
      }
      else
      {
        throw new Exception("Error : Init Euresys Grabber Failed");
      }
    }


    private void ImageRecieved(HObject image)
    {
      if (_imgSrc != null)
      {
        if (_imgSrc.IsInitialized())
          _imgSrc.Dispose();
      }

      _imgSrc = image;


      

      //_count++;
      BeginInvoke((Action)(() =>
      {
        _rcp.ProStats.TotalCount++;
        _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
        lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();// _count.ToString();
         lblYield.Text = (( (double) _rcp.ProStats.OKCount / (double) _rcp.ProStats.TotalCount )*100.0).ToString("0.00") + "%";
      } ));

      Run();
    }

    private void MainForm_CameraFrameReadyForDisplay(object sender, EventArgs e)
    {
      BeginInvoke((Action)(() =>
      {
        SetStatus(EqStatus.Auto);
      }));
      ImageRecieved(_euresysGrabber.SrcImage);

    }

    string[] _directions = new string[] { "Right", "Top", "Left", "Bottom" };

    HObject _imgTest;
    private void Run()
    {
      if (_imgSrc == null) return;

      // 根據實際光學配置，將影像轉向

      if(_imgTest!=null)
      {
        if(_imgTest.IsInitialized())
          _imgTest.Dispose();

      }

      _imgTest = _imgSrc.Clone();

      // 針對檢測項目，反轉亮暗場的影像
      HObject imgDoInsp = new HObject();

      try
      {
        int startTime = Environment.TickCount;


        if (chkFlipCol.Checked)
        {
          HOperatorSet.MirrorImage(_imgTest, out HObject imgTmp, "column");
          _imgTest.Dispose();
          _imgTest = imgTmp;
        }

        if (chkFlipRow.Checked)
        {
          HOperatorSet.MirrorImage(_imgTest, out HObject imgTmp, "row");
          _imgTest.Dispose();
          _imgTest = imgTmp;
        }

        if (chkImageInvert.Checked)
        {
          HOperatorSet.InvertImage(_imgTest, out imgDoInsp);
        }
        else
        {
          imgDoInsp = _imgTest.Clone();
        }


        _hwin.ClearWindow();
        _hwin.DispObj(_imgTest);
        hswin.SetFullImagePart();


        double dist = ((double)nudDistance.Value / _rcp.General.PixelSize * 1000.0);
        double chipTHS = chkChipEnable.Checked ? ((double)nudAreaChipping.Value / _rcp.General.PixelSize * 1000.0 ) : 255;
        double baliTHS = chkBaliEnable.Checked ? ((double)nudAreaBali.Value / _rcp.General.PixelSize * 1000.0 ) : 255;
        double areaChipping = chkChipEnable.Checked ? ((double)nudAreaChipping.Value / _rcp.General.PixelSize * 1000.0 ) : 9e9;
        double heightChipping = chkChipEnable.Checked ? ( 0.25 / _rcp.General.PixelSize * 1000.0 ) : 9e9;
        double widthChipping = chkChipEnable.Checked ? ( 0.25 / _rcp.General.PixelSize * 1000.0 ) : 9e9;
        double areaBali = chkBaliEnable.Checked ? ((double)nudAreaBali.Value / _rcp.General.PixelSize * 1000.0 ) : 9e9;


         // 找破片
         Algorithm.Instance.FindChipping(imgDoInsp, out HObject boundary, out HObject resultRegions, out HObject goldenPanel, dist,
        chipTHS, baliTHS, areaChipping, heightChipping, widthChipping, areaBali, out HTuple status);

        // 搜集破片面積和座標
        HTuple RegArea = new HTuple(), RegRows = new HTuple(), RegCols = new HTuple();
        HOperatorSet.AreaCenter(resultRegions, out RegArea, out RegRows, out RegCols);


        string OriCompressionFormat = Properties.Settings.Default.OriCompressionFormat;
        string DrawCompressionFormat = Properties.Settings.Default.DrawCompressionFormat;

        if (status != 0)
        {
          BeginInvoke((Action)(() =>
          {
            SetResult(AOIResult.NG);
          }));
          hswin.HalconWindow.DispText("定位失敗", "window", "top", "left", "red", new HTuple(), new HTuple());
          SaveImage(DateTime.Now.ToString("mmssfff"), "AlignError", _imgTest, OriCompressionFormat);//SaveImage(DateTime.Now.ToString("mmssfff"), "AlignError", _imgSrc);
          _imgTest.Dispose();
          imgDoInsp.Dispose();
          return;

        }

        // 找導角
        int RectL = 200;
        Algorithm.Instance.GetCornerOfPanel(imgDoInsp, out HObject panelBound, out HTuple rows, out HTuple cols, out status);

        //HOperatorSet.GenEmptyObj(out HObject cornerAll);
        HOperatorSet.GenEmptyObj(out HObject corXld);
        HTuple CorArea = new HTuple(), CorRows = new HTuple(), CorCols = new HTuple();
        for (int i = 0; i < 4; i++)
        {
          HOperatorSet.GenRectangle1(out HObject roi, rows[i] - RectL, cols[i] - RectL, rows[i] + RectL, cols[i] + RectL);
          Algorithm.Instance.DetectCorner(imgDoInsp, roi, out HObject contH, out HObject contV, out HObject contS,
              out HObject regCor, i, out HTuple rowC, out HTuple colC, out HTuple distHR, out HTuple distV,
              out HTuple distS, out HTuple area, out HTuple corStatus);
          
          //HOperatorSet.ConcatObj(cornerAll, regCor, out cornerAll);

          HOperatorSet.ConcatObj(corXld, contH, out corXld);
          HOperatorSet.ConcatObj(corXld, contV, out corXld);
          HOperatorSet.ConcatObj(corXld, contS, out corXld);

          // 搜尋 regCor 的座標
          //HOperatorSet.AreaCenter(regCor, out HTuple _regCorArea, out HTuple _regCorRow, out HTuple _regCorCol);
          CorArea = CorArea.TupleConcat(area);
          CorRows = CorRows.TupleConcat(rowC);
          CorCols = CorCols.TupleConcat(colC);

          double corAreaPxThr = ( _rcp.Chipping.MaxCornerArea[i] / _rcp.General.PixelSize * 1000.0 );

          if (chkChipEnable.Checked)
          {
            if (area < 0 || corStatus != 0) // 定位失敗情形，建一個假點，方便後續展示定位失敗
            {
              HOperatorSet.GenRegionPoints(out HObject regP, rows[i], cols[i]);
              HOperatorSet.ConcatObj(resultRegions, regP, out resultRegions);
            }
            else if ((area.D > corAreaPxThr) && _rcp.Chipping.chkCornerChipEnable[i])//else if (area.D > ((double)nudCornerLTMax.Value / _rcp.General.PixelSize * 1000.0 ))
            {
              HOperatorSet.ConcatObj(resultRegions, regCor, out resultRegions);
            }
          }
        }


        // 找SN
        Algorithm.Instance.FindIDSN(goldenPanel, _imgTest, out HObject regBCR, out HObject regQR, _bcrHandle, _qrHandle,
                                    out HTuple bcrString, out HTuple qrString);

         bool CompareIDRst = true;
         Invoke((Action) ( () =>//BeginInvoke((Action)(() =>
         {
          // BCR
          if (bcrString.Length != 0) tsstxtID.Text = bcrString;
          else tsstxtID.Clear();

           // QR code
          if (qrString.Length != 0)
          {
            tsstxtSN.Text = qrString;
          }
          else
          {
            tsstxtSN.Clear();
          }

           // Panel ID 比對
           if (chkIsIDCompare.Checked)
           {
              // barcode 和 qr 長度皆不為零
              if (bcrString.Length != 0 && qrString.Length != 0)
              { 
                 // barcode 和 qr 匹配
                 if (qrString.S.Contains(bcrString.S))
                 {
                    CompareIDRst = true;
                    tsstxtIsMatch.Text = "Match";
                    tsstxtIsMatch.BackColor = Color.Green;
                 }
                 else
                 {
                    CompareIDRst = false;
                    tsstxtIsMatch.Text = "Not Match";
                    tsstxtIsMatch.BackColor = Color.Red;
                 }
              }
              else
              {
                 CompareIDRst = false;
                 tsstxtIsMatch.Text = "Not Match";
                 tsstxtIsMatch.BackColor = Color.Red;
              }
           }
           else{
              CompareIDRst = true;
              tsstxtIsMatch.Text = "No Compare ID";
              tsstxtIsMatch.BackColor = Color.White;
           }
        }));

        _hwin.SetDraw("fill");
        _hwin.SetColor("green");
        _hwin.DispObj(boundary);
        _hwin.SetDraw("margin");
        _hwin.SetLineWidth(3);

        
        _hwin.SetColor("orange");
        _hwin.DispObj(corXld); 
        //_hwin.DispObj(cornerAll);


         // 顯示導角面積值
         HOperatorSet.QueryFont(_hwin, out HTuple hv_Font);
        HOperatorSet.SetFont(_hwin, hv_Font[0]+"-20");
         for (int i = 0; i < CorArea.Length; i++){
            _hwin.DispText(( CorArea[i].D * _rcp.General.PixelSize / 1000.0 ).ToString("0.00") + " mm^2", "image"
                           , CorRows.DArr[i] - 10, CorCols.DArr[i], "blue", new HTuple("box"), new HTuple("false"));

               //HOperatorSet.DispText(_hwinbuf,( regCorArea[i].D * _rcp.General.PixelSize / 1000.0 ).ToString("0.00") + " mm^2", "image"
               //               , regCorRows.DArr[i] - 10, regCorCols.DArr[i], "blue", new HTuple("box"), new HTuple("false"));
         }


        _hwin.SetColor("red");
        _hwin.DispObj(resultRegions);

            //HOperatorSet.SetColor("red", _hwinbuf);
            //HOperatorSet.DispObj(resultRegions, _hwinbuf);

            // 顯示 chipping 和 bali 面積值
         HOperatorSet.SetFont(_hwin, hv_Font[0]+"-20");
         for (int i = 0; i < RegArea.Length; i++){
            _hwin.DispText(( RegArea[i].D * _rcp.General.PixelSize / 1000.0 ).ToString("0.00") + " mm^2", "image"
                           , RegRows[i].D - 10, RegCols[i].D
                           , "blue", new HTuple("box"), new HTuple("false"));

               //HOperatorSet.DispText(_hwinbuf,( rstRegionArea[i].D * _rcp.General.PixelSize / 1000.0 ).ToString("0.00") + " mm^2", "image"
               //, rstRegionRows[i].D - 10, rstRegionCols[i].D
               //, "blue", new HTuple("box"), new HTuple("false"));
         }

        _hwin.DispObj(regBCR);
        _hwin.DispObj(regQR);

         // 秀出NG的XX
         HOperatorSet.AreaCenter(resultRegions, out HTuple defectArea, out HTuple defectRow, out HTuple defectCol);
        if (defectArea.Length > 0)
        {
               //HOperatorSet.GenCrossContourXld(out HObject cross, defectRow, defectCol, 600, new HTuple(45).TupleRad());
               //_hwin.DispObj(cross);
               for (int i = 0; i < defectArea.Length; i++)
               {
                  HOperatorSet.GenCircleContourXld(out HObject circleNg, defectRow[i], defectCol[i]
                  , 300, 0, 6.28318, "positive", 1);
                  _hwin.SetLineWidth(1);
                  _hwin.DispObj(circleNg);
               }
         }


            
        //_hwin.SetColor("red");
        //_hwin.DispObj(errCorner);


         // 若count obj為零則OK
         HOperatorSet.CountObj(resultRegions, out HTuple num);

        AOIResult result;
        if (bcrString.Length == 0)
        {
          bcrString = DateTime.Now.ToString("HHmmss");
          result = AOIResult.NG;
        }
        else if(!CompareIDRst){
            result = AOIResult.NG;
         }
        else
          result = (num == 0) ? AOIResult.OK : AOIResult.NG;


        if (num == 0)
        {
          BeginInvoke((Action)(() =>
          {
            SetResult(result);

          }));
          
          SaveImage(bcrString, "OK", _imgTest, OriCompressionFormat);//SaveImage(bcrString, "OK", _imgSrc);

        }
        else
        {
          BeginInvoke((Action)(() =>
          {
            SetResult(result);

          }));
 
          Task.Run(() =>
          {
            Algorithm.Instance.GenNGImage(_imgTest, boundary, resultRegions, corXld, out HObject imgDefect, _rcp.General.PixelSize
            , CorArea, CorRows, CorCols
            , RegArea, RegRows, RegCols); //Algorithm.Instance.GenNGImage(_imgSrc, boundary, resultRegions, out HObject imgDefect);
            SaveImage(bcrString, "NG", imgDefect, DrawCompressionFormat, true); 
          });

          SaveImage(bcrString, "NG_Ori", _imgTest, OriCompressionFormat); //SaveImage(bcrString, "NG_Ori", _imgSrc);


        }

        

         BeginInvoke((Action) ( () =>
         {
           if (result.Equals(AOIResult.OK))
           {
             _rcp.ProStats.OKCount++;
             _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
           }
           else
           {
             _rcp.ProStats.NGCount++;
             _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
           }
           lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();
           lblYield.Text = ( ( (double) _rcp.ProStats.OKCount / (double) _rcp.ProStats.TotalCount ) * 100.0 ).ToString("0.00") + "%";
         } ));

        if (chkIsComm.Checked)
        {
          // 先寫ID: D2442
          WriteStr(2442, bcrString);
          // 再寫Result: D2441
          _mcProtoUDP.WriteWordD(2441, (result == AOIResult.OK) ? 1 : 2);
          // 最後觸發Index變更: D2440
          _mcProtoUDP.WriteWordD(2440, (++_hd1IDX) % 100);

        }


        Console.WriteLine(Environment.TickCount - startTime);
      }
      catch (Exception ex)
      {
        BeginInvoke((Action)(() =>
        {
          SetResult(AOIResult.NG);
        }));
        hswin.HalconWindow.DispText("Error", "window", "top", "left", "red", new HTuple(), new HTuple());


        SaveImage(DateTime.Now.ToString("mmssfff"), "UnknownError", _imgTest, Properties.Settings.Default.OriCompressionFormat); //SaveImage(DateTime.Now.ToString("mmssfff"), "UnknownError", _imgSrc); 
      }
      imgDoInsp.Dispose();
      //GC.Collect();
    }



    public void SaveImage(string id, string type, HObject img, string compressionFormat = "bmp", bool isDispose = false)
    {
      Task.Run(() =>
      {
        try
        {
          string savingFolder = Properties.Settings.Default.SavingFolder + "\\" + DateTime.Now.ToString("yyyyMMdd");
          if (!Directory.Exists(savingFolder)) Directory.CreateDirectory(savingFolder);

          // 確認是否超過筆數，超過就刪掉第一筆(最舊的資料)
          int saveMaxNum = Properties.Settings.Default.SaveImageNum;
          string[] imgFiles = Directory.GetFiles(savingFolder);

          int exceedNum = imgFiles.Length - saveMaxNum;
          for (int i = 0; i <= exceedNum; i++)
          {
            File.Delete(imgFiles[i]);
          }

          //string compressionFormat = Properties.Settings.Default.CompressionFormat;
          DateTime now = DateTime.Now;
          //string id = now.ToString("mmssfff");
          string fileName = now.ToString("yyyyMMdd_HHmm_") + id + "_" + type;
          HOperatorSet.WriteImage(img, compressionFormat, 0, savingFolder + "\\" + fileName);
          
          if (isDispose) 
            img.Dispose();
        }
        catch

        {

        }
      });



    }


    private void englishToolStripMenuItem_Click(object sender, EventArgs e)
    {
      selectLanguage = "en";
      ChangeLanguage(selectLanguage);

    }

    private void chineeseToolStripMenuItem_Click(object sender, EventArgs e)
    {
      selectLanguage = "zh";
      ChangeLanguage(selectLanguage);
    }


    private void ChangeLanguage(string language)
    {
      if (string.IsNullOrEmpty(language))
        return;
      Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(language);
      switch (language)
      {
        case "en":
          resourceManager = new ResourceManager("OneCamBasler.Language.en", System.Reflection.Assembly.GetExecutingAssembly());
          break;
        case "zh":
          resourceManager = new ResourceManager("OneCamBasler.Language.zh", System.Reflection.Assembly.GetExecutingAssembly());
          break;
        default:
          break;
      }
      this.Controls.Clear();
      InitializeComponent();
    }


    private void ChangeAuthority(Authority authority)
    {
      switch (authority)
      {
        case Authority.Operator:
          toolStrip_AuthorityVal.Text = "Operator";
          settingToolStripMenuItem.Enabled = false;
          logInToolStripMenuItem.Enabled = true;

          break;
        case Authority.Engineer:
          toolStrip_AuthorityVal.Text = "Engineer";
          settingToolStripMenuItem.Enabled = true;
          logInToolStripMenuItem.Enabled = false;
          break;
        default:
          break;
      }
    }



    private void logInToolStripMenuItem_Click(object sender, EventArgs e)
    {
      string passWord = iniData["Authority"]["Password"];
      string checkPassword = iniData["Authority"]["Enable"];
      LogForm logForm = new LogForm();
      if (checkPassword == "true")
      {
        if (logForm.ShowDialog() != DialogResult.OK || logForm.PassWord != passWord)
        {
          MessageBox.Show("Password is not correct,please check!");
          return;
        }

      }
      logForm.Dispose();
      MessageBox.Show("Log in Sucessfully!");
      authority = Authority.Engineer;
      ChangeAuthority(authority);
    }

    private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (authority == Authority.Engineer)
      {
        MessageBox.Show("Log out!");
        authority = Authority.Operator;
        ChangeAuthority(authority);
      }

    }

    private void settingToolStripMenuItem_Click(object sender, EventArgs e)
    {
      using (SettingForm settingForm = new SettingForm())
      {
        settingForm.Password = iniData["Authority"]["Password"];
        if (settingForm.ShowDialog() == DialogResult.OK)
        {
          iniData["Authority"]["Password"] = settingForm.Password;
          iniParser.WriteFile(CONFIGPATH, iniData);

        }
      }
    }

    private void infomationToolStripMenuItem_Click(object sender, EventArgs e)
    {
      using (InfoForm infoForm = new InfoForm())
      {
        infoForm.ShowDialog();

      }
    }

    private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
    {

    }

    private void toolStripBtn_Live_Click(object sender, EventArgs e)
    {

      _euresysGrabber.Live();

      toolStripBtn_Live.Enabled = false;
      toolStripBtn_Stop.Enabled = true;
      toolStripBtn_CamSetting.Enabled = false;
      toolStripBtn_SoftTrig.Enabled = true;

      SetStatus(EqStatus.Auto);

      //_rcp.ProStats.TotalCount = 0;//_count = 0;
      //lblCount.Text = _rcp.ProStats.TotalCount.ToString();// _count.ToString();

      }

    private void SetStatus(EqStatus status)
    {
      switch (status)
      {
        case EqStatus.Idle:
          lblStatus.Text = "停止";
          lblStatus.BackColor = Color.Yellow;
          break;
        case EqStatus.Auto:
          lblStatus.Text = "啟動";
          lblStatus.BackColor = Color.Green;
          break;
        case EqStatus.Detecting:
          lblStatus.Text = "檢測中";
          lblStatus.BackColor = Color.Blue;
          break;
        case EqStatus.Alarm:
          lblStatus.Text = "Alarm";
          lblStatus.BackColor = Color.Red;
          break;
      }
    }

    private void SetResult(AOIResult result)
    {
      switch (result)
      {
        case AOIResult.Idle:
          lblResult.Text = "";
          lblResult.BackColor = SystemColors.Control;
          break;
        case AOIResult.OK:
          lblResult.Text = "OK";
          lblResult.BackColor = Color.Green;
          break;
        case AOIResult.NG:
          lblResult.Text = "NG";
          lblResult.BackColor = Color.Red;
          break;
      }
    }

    private void toolStripBtn_Stop_Click(object sender, EventArgs e)
    {

      _euresysGrabber.Stop();
      toolStripBtn_Live.Enabled = true;
      toolStripBtn_Stop.Enabled = true;
      toolStripBtn_CamSetting.Enabled = true;
      toolStripBtn_SoftTrig.Enabled = true;
      SetStatus(EqStatus.Idle);

    }

    private void hSmartWindowControl1_HMouseMove(object sender, HMouseEventArgs e)
    {
         
      if (_imgSrc == null){
        toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
        toolStrip_PixelValue.Text = "-";
        return;
      }

      HOperatorSet.TestEqualObj(_imgSrc, _EmptyObj, out HTuple isEmpty);
      if(isEmpty.Equals(1)){
         toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
         toolStrip_PixelValue.Text = "-";
         return;
      }

      HTuple row = new HTuple();
      HTuple col = new HTuple();
      HTuple grayval = new HTuple();

      col = Math.Round(e.X);
      row = Math.Round(e.Y);

      HOperatorSet.GetImageSize(_imgSrc, out HTuple width, out HTuple height);
      if ((col >= width || col <= 0) || (row >= height || row <= 0))
      {
        toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
        toolStrip_PixelValue.Text = "-";
        return;
      }
      HOperatorSet.GetGrayval(_imgSrc, row, col, out grayval);
      toolStrip_PixelPosValue.Text = string.Format("({0},{1})", col, row);
      toolStrip_PixelValue.Text = grayval.ToString();

      row.Dispose();
      col.Dispose();
      grayval.Dispose();
    }

    private void toolStripBtn_CamSetting_Click(object sender, EventArgs e)
    {
      using (OpenFileDialog of = new OpenFileDialog())
      {
        of.Filter = "Camera feature(*.mfs)|*.mfs";
        if (of.ShowDialog() == DialogResult.OK)
        {
          try
          {
            // 

            MessageBox.Show("Load Camera Setting");
          }
          catch (Exception ex)
          {

            MessageBox.Show(ex.Message);
          }

        }
      }
    }

    private void toolStripBtn_SoftTrig_Click(object sender, EventArgs e)
    {
      try
      {
        _euresysGrabber.SoftTrig();

      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message);
      }
    }


    private void btnLoadImage_Click(object sender, EventArgs e)
    {
      OpenFileDialog ofd = new OpenFileDialog();
      if (ofd.ShowDialog() == DialogResult.OK)
      {
        HOperatorSet.ReadImage(out HObject img, ofd.FileName);
        ImageRecieved(img);

            //timer1.Enabled = true;
      }
    }

    private void btnInspectOnce_Click(object sender, EventArgs e)
    {
      Run();
    }

    private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      FormSystemSettings fss = new FormSystemSettings();
      fss.ShowDialog();
    }

    //private int _count = 0;
    private void btnReset_Click(object sender, EventArgs e)
    {
      DialogResult msg = MessageBox.Show("確定要清除計數 ?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

      if (msg == DialogResult.No) return;
        
      _rcp.ProStats.TotalCount = 0;
      _rcp.ProStats.OKCount = 0;
      _rcp.ProStats.NGCount = 0;
      //_count = 0;

      lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();//_count.ToString();
      lblYield.Text = ( (double) _rcp.ProStats.OKCount / (double) _rcp.ProStats.TotalCount ).ToString("0.00") + "%";

      _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
    }

    private void chkBaliEnable_CheckedChanged(object sender, EventArgs e)
    {
      nudAreaBali.Enabled = chkBaliEnable.Checked;
    }

    private void chkChipEnable_CheckedChanged(object sender, EventArgs e)
    {
      nudAreaChipping.Enabled = chkChipEnable.Checked;
      nudCornerLTMax.Enabled = chkChipEnable.Checked;
    }

    private void btnApply_Click(object sender, EventArgs e)
    {


    }

    private void Communicate()
    {
      // 測localhost
      try
      {
        _mcProtoUDP.LocalIp = txtPCIP.Text;
        _mcProtoUDP.LocalPort = Convert.ToInt32(txtPort.Text);

        _mcProtoUDP.PlcIp = txtPLCIP.Text;
        _mcProtoUDP.PlcPort = Convert.ToInt32(txtPort.Text); ;

        _mcProtoUDP.PlcDataType = enumPlcDataType.Binary;

        _mcProtoUDP.Connect();
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message);
      }
    }


    private void btnConnect_Click(object sender, EventArgs e)
    {
      Communicate();
    }

    private void btnRead_Click(object sender, EventArgs e)
    {
      if (!CheckCanComm(false)) return;

      int DeviceNumber = Convert.ToInt32(txtDevice.Text.Trim());
      if (chkString.Checked)
      {
        ReadStr(DeviceNumber, out string msg);
        txtData.Text = msg;
      }
      else
      {
        string Data = _mcProtoUDP.ReadWordD(DeviceNumber);
        txtData.Text = Data;
      }
    }

    private void btnWrite_Click(object sender, EventArgs e)
    {
      if (!CheckCanComm(true)) return;
      int DeviceNumber = Convert.ToInt32(txtDevice.Text.Trim());

      if (chkString.Checked)
      {
        WriteStr(DeviceNumber, txtData.Text);
      }
      else
      {
        int Data = Convert.ToInt32(txtData.Text.Trim());
        _mcProtoUDP.WriteWordD(DeviceNumber, Data);
      }
    }


    private void ReadStr(int deviceNum, out string str)
    {
      short[] dataArr = new short[8];
      for (int i = 0; i < dataArr.Length; i++)
      {
        dataArr[i] = Convert.ToInt16(_mcProtoUDP.ReadWordD(deviceNum + i));
      }
      str = Int16ToStr(dataArr);
    }

    private void WriteStr(int deviceNum, string str)
    {
      short[] dataArr = StrToInt16(str);
      for (int i = 0; i < dataArr.Length; i++)
      {
        _mcProtoUDP.WriteWordD(deviceNum + i, dataArr[i]);
      }
    }

    private bool CheckCanComm(bool isWrite)
    {
      if (txtDevice.Text == "") return false;
      if (!int.TryParse(txtDevice.Text, out int tmp))
      {
        MessageBox.Show("D值輸入錯誤");
        return false;
      }
      if (isWrite && !chkString.Checked && !int.TryParse(txtData.Text, out int zzzz))
      {
        MessageBox.Show("不可在一般模式送出字串");
        return false;
      }
      return true;
    }

    private string Int16ToStr(short[] data)
    {
      if (data == null)
      {
        return "";
      }
      int num = data.Length;
      string dst = "";
      //if (mPLCControlX64.GetDeviceData(deviceList, out dataList) < 0)
      //    ErrorEvent?.Invoke(eError.PLCReadParamError.ToString() + "(" + ((int)eError.PLCReadParamError).ToString() + ")");
      for (int i = 0; i < num; i++)
      {
        int D1 = data[i] % 256;
        int D2 = data[i] / 256;

        try
        {
          if (D1 != 0)
          {
            dst = dst + Convert.ToChar(D1);
          }
          if (D2 != 0)
          {
            dst = dst + Convert.ToChar(D2);
          }
        }
        catch (Exception ex)
        {

        }

      }

      return dst;
    }
    private short[] StrToInt16(string data)
    {
      int strNum = data.Length;
      short[] int16Out = new short[Convert.ToInt16(Math.Ceiling((double)strNum / 2))];
      char[] charArray = data.ToCharArray();
      for (int i = 0; i < strNum; i++)
      {
        if (i % 2 == 0)
          int16Out[i / 2] += Convert.ToInt16(charArray[i]);
        else
          int16Out[i / 2] += Convert.ToInt16(Convert.ToInt16(charArray[i]) * 256);


      }
      return int16Out;
    }

    private void btnSaveAs_Click(object sender, EventArgs e)
    {
      string camParam = Microsoft.VisualBasic.Interaction.InputBox("請輸入Recipe名稱: ", "");
      if (camParam == "") return;


      _rcp.IDCompare.Checked = chkIsIDCompare.Checked;
      _rcp.Chipping.Enable = chkChipEnable.Checked;
      _rcp.Chipping.DefectArea = (double)nudAreaChipping.Value;

      _rcp.Chipping.chkCornerChipEnable[0] = chkCornerChipRTEnable.Checked;
      _rcp.Chipping.chkCornerChipEnable[1] = chkCornerChipLTEnable.Checked;
      _rcp.Chipping.chkCornerChipEnable[2] = chkCornerChipLBEnable.Checked;
      _rcp.Chipping.chkCornerChipEnable[3] = chkCornerChipRBEnable.Checked;

      _rcp.Chipping.MaxCornerArea[0] = (double)nudCornerRTMax.Value;
      _rcp.Chipping.MaxCornerArea[1] = (double)nudCornerLTMax.Value;
      _rcp.Chipping.MaxCornerArea[2] = (double)nudCornerLBMax.Value;
      _rcp.Chipping.MaxCornerArea[3] = (double)nudCornerRBMax.Value;

      _rcp.Bali.Enable = chkBaliEnable.Checked;
      _rcp.Bali.DefectArea = (double)nudAreaBali.Value;

      _rcp.General.IsLightBackground = chkImageInvert.Checked;
      _rcp.General.PixelSize = (double)nudPixelSize.Value;
      _rcp.General.EdgeInspRange = (double)nudDistance.Value;
      _rcp.General.IsFlipColumn = chkFlipCol.Checked;
      _rcp.General.IsFlipRow = chkFlipRow.Checked;
      _rcp.General.IsCommunicate = chkIsComm.Checked;

      _rcp.Save(_rcpFolder + camParam + ".json");
      cmbRecipe.Text = camParam;
    }

    private void cmbRecipe_Click(object sender, EventArgs e)
    {
      if (!Directory.Exists(_rcpFolder)) Directory.CreateDirectory(_rcpFolder);
      string[] rcpList = Directory.GetFiles(_rcpFolder);
      cmbRecipe.Items.Clear();
      for (int i = 0; i < rcpList.Length; i++)
      {
        string rcpName = Path.GetFileNameWithoutExtension(rcpList[i]);
        cmbRecipe.Items.Add(rcpName);
      }
    }

    private void cmbRecipe_SelectedIndexChanged(object sender, EventArgs e)
    {
      string rcpName = (string)cmbRecipe.SelectedItem;
      _rcp = Recipe.Load(_rcpFolder + rcpName + ".json");
      UpdateUI();
    }


    private void UpdateUI()
    {
      if (_rcp.ProStats.TotalCount > 0) { 
      lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();
      lblYield.Text = ( ( (double) _rcp.ProStats.OKCount / (double) _rcp.ProStats.TotalCount ) * 100.0 ).ToString("0.00") + "%";
      }
      chkIsIDCompare.Checked = _rcp.IDCompare.Checked;

      chkChipEnable.Checked = _rcp.Chipping.Enable;
      nudAreaChipping.Value = (decimal)_rcp.Chipping.DefectArea;

      chkCornerChipRTEnable.Checked = _rcp.Chipping.chkCornerChipEnable[0];
      chkCornerChipLTEnable.Checked = _rcp.Chipping.chkCornerChipEnable[1];
      chkCornerChipLBEnable.Checked = _rcp.Chipping.chkCornerChipEnable[2];
      chkCornerChipRBEnable.Checked = _rcp.Chipping.chkCornerChipEnable[3];

      nudCornerRTMax.Value = (decimal) _rcp.Chipping.MaxCornerArea[0];
      nudCornerLTMax.Value = (decimal) _rcp.Chipping.MaxCornerArea[1];
      nudCornerLBMax.Value = (decimal) _rcp.Chipping.MaxCornerArea[2];
      nudCornerRBMax.Value = (decimal) _rcp.Chipping.MaxCornerArea[3];

      chkBaliEnable.Checked = _rcp.Bali.Enable;
      nudAreaBali.Value = (decimal)_rcp.Bali.DefectArea;

      chkImageInvert.Checked = _rcp.General.IsLightBackground;
      nudPixelSize.Value = (decimal)_rcp.General.PixelSize;
      nudDistance.Value = (decimal)_rcp.General.EdgeInspRange;
      chkFlipCol.Checked = _rcp.General.IsFlipColumn;
      chkFlipRow.Checked = _rcp.General.IsFlipRow;
      chkIsComm.Checked = _rcp.General.IsCommunicate;
    }

      private void FormMain_Load(object sender, EventArgs e)
      {
         if (iniData["Euresys"]["Enable"] == "true")
         {
            _euresysGrabber.DoGoLow += _euresysGrabber_DoGoLow;
         }
      }

      private void timer1_Tick(object sender, EventArgs e)
      {
         Run();
      }

      private void chkIsComm_CheckedChanged(object sender, EventArgs e)
      {

      }
   }
}
