using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneEuresysTemplate
{
    public class Algorithm
    {
        static Algorithm _instance;
        public static Algorithm Instance
        {
            get { return _instance ?? (new Algorithm()); }
        }

        #region Halcon Process
        public void DetectCorner(HObject ho_Image, HObject ho_ROI, out HObject ho_ContH,
      out HObject ho_ContV, out HObject ho_ContS, out HObject ho_RegCorner, HTuple hv_CaseC,
      out HTuple hv_RowC, out HTuple hv_ColC, out HTuple hv_DistH, out HTuple hv_DistV,
      out HTuple hv_DistS, out HTuple hv_Area, out HTuple hv_Status)
        {




            // Local iconic variables 

            HObject ho_ImageReduced = null, ho_ImagePart = null;
            HObject ho_Regions = null, ho_SelectedRegions = null, ho_RegionUnion = null;
            HObject ho_RegionFillUp = null, ho_ConnectedRegions = null;
            HObject ho_RegionPanel = null, ho_ContoursOrtho = null, ho_ContourOrtho = null;
            HObject ho_RegionLines1 = null, ho_RegionLines2 = null, ho_ContoursSlide = null;
            HObject ho_ContourSlide = null, ho_ContAll = null, ho_RegAll = null;

            // Local control variables 

            HTuple hv_RowO = new HTuple(), hv_ColO = new HTuple();
            HTuple hv_RowTmp = new HTuple(), hv_ColTmp = new HTuple();
            HTuple hv_LineH = new HTuple(), hv_LineV = new HTuple();
            HTuple hv_P1 = new HTuple(), hv_P2 = new HTuple(), hv_P3 = new HTuple();
            HTuple hv_P4 = new HTuple(), hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Index1 = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_MetroH = new HTuple();
            HTuple hv_MetroV = new HTuple(), hv_RowHV = new HTuple();
            HTuple hv_ColHV = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_SlideWidth = new HTuple(), hv_LineIR = new HTuple();
            HTuple hv_LineIC = new HTuple(), hv_RAngle = new HTuple();
            HTuple hv_HomMat2DIdentity = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_Qx = new HTuple(), hv_Qy = new HTuple(), hv_SlideHandle = new HTuple();
            HTuple hv_MetroS = new HTuple(), hv_RowHS = new HTuple();
            HTuple hv_ColHS = new HTuple(), hv_RowVS = new HTuple();
            HTuple hv_ColVS = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_PointOrder = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ContH);
            HOperatorSet.GenEmptyObj(out ho_ContV);
            HOperatorSet.GenEmptyObj(out ho_ContS);
            HOperatorSet.GenEmptyObj(out ho_RegCorner);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionPanel);
            HOperatorSet.GenEmptyObj(out ho_ContoursOrtho);
            HOperatorSet.GenEmptyObj(out ho_ContourOrtho);
            HOperatorSet.GenEmptyObj(out ho_RegionLines1);
            HOperatorSet.GenEmptyObj(out ho_RegionLines2);
            HOperatorSet.GenEmptyObj(out ho_ContoursSlide);
            HOperatorSet.GenEmptyObj(out ho_ContourSlide);
            HOperatorSet.GenEmptyObj(out ho_ContAll);
            HOperatorSet.GenEmptyObj(out ho_RegAll);
            hv_RowC = new HTuple();
            hv_ColC = new HTuple();
            hv_DistH = new HTuple();
            hv_DistV = new HTuple();
            hv_DistS = new HTuple();
            hv_Area = new HTuple();
            hv_Status = new HTuple();
            try
            {
                hv_Status.Dispose();
                hv_Status = -1;
                hv_DistH.Dispose();
                hv_DistH = -1;
                hv_DistV.Dispose();
                hv_DistV = -1;
                hv_DistS.Dispose();
                hv_DistS = -1;
                hv_Area.Dispose();
                hv_Area = -1;
                try
                {
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                    ho_ImagePart.Dispose();
                    HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart);
                    //紀錄從crop造成的位移，讓HObject之後轉回全域座標
                    hv_RowO.Dispose(); hv_ColO.Dispose(); hv_RowTmp.Dispose(); hv_ColTmp.Dispose();
                    HOperatorSet.SmallestRectangle1(ho_ROI, out hv_RowO, out hv_ColO, out hv_RowTmp,
                        out hv_ColTmp);

                    //Find Measurement References
                    ho_Regions.Dispose();
                    HOperatorSet.AutoThreshold(ho_ImagePart, out ho_Regions, 2);
                    ho_SelectedRegions.Dispose();
                    HOperatorSet.SelectGray(ho_Regions, ho_ImagePart, out ho_SelectedRegions,
                        "mean", "and", 128, 255);
                    ho_RegionUnion.Dispose();
                    HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                    ho_RegionFillUp.Dispose();
                    HOperatorSet.FillUp(ho_RegionUnion, out ho_RegionFillUp);
                    //opening_rectangle1 (RegionFillUp, Rectangle, 10, 10)

                    ho_ConnectedRegions.Dispose();
                    HOperatorSet.Connection(ho_RegionFillUp, out ho_ConnectedRegions);
                    ho_RegionPanel.Dispose();
                    HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_RegionPanel, "max_area",
                        70);




                    hv_LineH.Dispose();
                    hv_LineH = new HTuple();
                    hv_LineV.Dispose();
                    hv_LineV = new HTuple();
                    hv_P1.Dispose(); hv_P2.Dispose(); hv_P3.Dispose(); hv_P4.Dispose();
                    RE1P(ho_RegionPanel, out hv_P1, out hv_P2, out hv_P3, out hv_P4);
                    if ((int)(new HTuple(hv_CaseC.TupleEqual(0))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P1, hv_P2);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P4, hv_P1);
                        }
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(1))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P1, hv_P2);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P2, hv_P3);
                        }
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(2))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P3, hv_P4);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P2, hv_P3);
                        }
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(3))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P3, hv_P4);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P4, hv_P1);
                        }
                    }


                    //gen_cross_contour_xld (Cross1, P1[0], P1[1], 60, 0.785398)
                    //gen_cross_contour_xld (Cross2, P2[0], P2[1], 60, 0.785398)
                    //gen_cross_contour_xld (Cross3, P3[0], P3[1], 60, 0.785398)
                    //gen_cross_contour_xld (Cross4, P4[0], P4[1], 60, 0.785398)

                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_ImagePart, out hv_Width, out hv_Height);
                    hv_MetrologyHandle.Dispose();
                    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    //第一條，找水平
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Index.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineH.TupleSelect(
                            0), hv_LineH.TupleSelect(1), hv_LineH.TupleSelect(2), hv_LineH.TupleSelect(
                            3), 40, 5, 1, 40, ((new HTuple("min_score")).TupleConcat("measure_transition")).TupleConcat(
                            "measure_select"), ((new HTuple(0.1)).TupleConcat("negative")).TupleConcat(
                            "last"), out hv_Index);
                    }

                    //第二條，找垂直
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Index1.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineV.TupleSelect(
                            0), hv_LineV.TupleSelect(1), hv_LineV.TupleSelect(2), hv_LineV.TupleSelect(
                            3), 40, 5, 1, 30, ((new HTuple("min_score")).TupleConcat("measure_select")).TupleConcat(
                            "measure_transition"), ((new HTuple(0.4)).TupleConcat("last")).TupleConcat(
                            "negative"), out hv_Index1);
                    }

                    HOperatorSet.ApplyMetrologyModel(ho_ImagePart, hv_MetrologyHandle);
                    ho_ContoursOrtho.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_ContoursOrtho, hv_MetrologyHandle,
                        "all", "all", out hv_Row, out hv_Column);
                    ho_ContourOrtho.Dispose();
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_ContourOrtho, hv_MetrologyHandle,
                        "all", "all", 1.5);
                    hv_MetroH.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, 0, "all", "result_type",
                        (((new HTuple("row_begin")).TupleConcat("column_begin")).TupleConcat(
                        "row_end")).TupleConcat("column_end"), out hv_MetroH);
                    hv_MetroV.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, 1, "all", "result_type",
                        (((new HTuple("row_begin")).TupleConcat("column_begin")).TupleConcat(
                        "row_end")).TupleConcat("column_end"), out hv_MetroV);

                    //HV交點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowHV.Dispose(); hv_ColHV.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_MetroH.TupleSelect(0), hv_MetroH.TupleSelect(
                            1), hv_MetroH.TupleSelect(2), hv_MetroH.TupleSelect(3), hv_MetroV.TupleSelect(
                            0), hv_MetroV.TupleSelect(1), hv_MetroV.TupleSelect(2), hv_MetroV.TupleSelect(
                            3), out hv_RowHV, out hv_ColHV, out hv_IsOverlapping);
                    }
                    //output到全域座標
                    hv_RowC.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowC = hv_RowHV + hv_RowO;
                    }
                    hv_ColC.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColC = hv_ColHV + hv_ColO;
                    }
                    //斜邊找兩線交點轉45度

                    hv_SlideWidth.Dispose();
                    hv_SlideWidth = 25;
                    hv_LineIR.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineIR = new HTuple();
                        hv_LineIR = hv_LineIR.TupleConcat(hv_RowHV, hv_RowHV);
                    }
                    hv_LineIC.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineIC = new HTuple();
                        hv_LineIC = hv_LineIC.TupleConcat(hv_ColHV - (hv_SlideWidth / 2));
                        hv_LineIC = hv_LineIC.TupleConcat(hv_ColHV + (hv_SlideWidth / 2));
                    }
                    hv_RAngle.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RAngle = (((hv_CaseC + 3) % 4) * 90) + 45;
                    }
                    hv_HomMat2DIdentity.Dispose();
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2DRotate.Dispose();
                        HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, hv_RAngle.TupleRad(), hv_RowHV,
                            hv_ColHV, out hv_HomMat2DRotate);
                    }
                    hv_Qx.Dispose(); hv_Qy.Dispose();
                    HOperatorSet.AffineTransPoint2d(hv_HomMat2DRotate, hv_LineIR, hv_LineIC,
                        out hv_Qx, out hv_Qy);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionLines1.Dispose();
                        HOperatorSet.GenRegionLine(out ho_RegionLines1, hv_LineIR.TupleSelect(0),
                            hv_LineIC.TupleSelect(0), hv_LineIR.TupleSelect(1), hv_LineIC.TupleSelect(
                            1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionLines2.Dispose();
                        HOperatorSet.GenRegionLine(out ho_RegionLines2, hv_Qx.TupleSelect(0), hv_Qy.TupleSelect(
                            0), hv_Qx.TupleSelect(1), hv_Qy.TupleSelect(1));
                    }

                    hv_SlideHandle.Dispose();
                    HOperatorSet.CreateMetrologyModel(out hv_SlideHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_SlideHandle, hv_Width, hv_Height);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Index.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_SlideHandle, hv_Qx.TupleSelect(
                            0), hv_Qy.TupleSelect(0), hv_Qx.TupleSelect(1), hv_Qy.TupleSelect(1),
                            20, 5, 1.5, 25, (((new HTuple("min_score")).TupleConcat("num_measures")).TupleConcat(
                            "measure_select")).TupleConcat("measure_transition"), (((new HTuple(0.1)).TupleConcat(
                            10)).TupleConcat("first")).TupleConcat("positive"), out hv_Index);//sigma=1.0
                    }

                    HOperatorSet.ApplyMetrologyModel(ho_ImagePart, hv_SlideHandle);

                    ho_ContoursSlide.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_ContoursSlide, hv_SlideHandle,
                        "all", "all", out hv_Row, out hv_Column);
                    ho_ContourSlide.Dispose();
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_ContourSlide, hv_SlideHandle,
                        "all", "all", 1.5);
                    hv_MetroS.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_SlideHandle, 0, "all", "result_type",
                        (((new HTuple("row_begin")).TupleConcat("column_begin")).TupleConcat(
                        "row_end")).TupleConcat("column_end"), out hv_MetroS);

                    //HS交點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowHS.Dispose(); hv_ColHS.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_MetroH.TupleSelect(0), hv_MetroH.TupleSelect(
                            1), hv_MetroH.TupleSelect(2), hv_MetroH.TupleSelect(3), hv_MetroS.TupleSelect(
                            0), hv_MetroS.TupleSelect(1), hv_MetroS.TupleSelect(2), hv_MetroS.TupleSelect(
                            3), out hv_RowHS, out hv_ColHS, out hv_IsOverlapping);
                    }
                    //VS交點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowVS.Dispose(); hv_ColVS.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_MetroS.TupleSelect(0), hv_MetroS.TupleSelect(
                            1), hv_MetroS.TupleSelect(2), hv_MetroS.TupleSelect(3), hv_MetroV.TupleSelect(
                            0), hv_MetroV.TupleSelect(1), hv_MetroV.TupleSelect(2), hv_MetroV.TupleSelect(
                            3), out hv_RowVS, out hv_ColVS, out hv_IsOverlapping);
                    }

                    //產生展示線(+O的距離是為了畫上原圖；)

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContH.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContH, ((hv_RowHV + hv_RowO)).TupleConcat(
                            hv_RowHS + hv_RowO), ((hv_ColHV + hv_ColO)).TupleConcat(hv_ColHS + hv_ColO));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContV.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContV, ((hv_RowHV + hv_RowO)).TupleConcat(
                            hv_RowVS + hv_RowO), ((hv_ColHV + hv_ColO)).TupleConcat(hv_ColVS + hv_ColO));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContS.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContS, ((hv_RowVS + hv_RowO)).TupleConcat(
                            hv_RowHS + hv_RowO), ((hv_ColVS + hv_ColO)).TupleConcat(hv_ColHS + hv_ColO));
                    }
                    //計算距離
                    hv_DistH.Dispose();
                    HOperatorSet.DistancePp(hv_RowHV, hv_ColHV, hv_RowHS, hv_ColHS, out hv_DistH);
                    hv_DistV.Dispose();
                    HOperatorSet.DistancePp(hv_RowHV, hv_ColHV, hv_RowVS, hv_ColVS, out hv_DistV);
                    hv_DistS.Dispose();
                    HOperatorSet.DistancePp(hv_RowVS, hv_ColVS, hv_RowHS, hv_ColHS, out hv_DistS);
                    //計算面積
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContAll.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContAll, ((((hv_RowHV.TupleConcat(
                            hv_RowHS))).TupleConcat(hv_RowVS))).TupleConcat(hv_RowHV), ((((hv_ColHV.TupleConcat(
                            hv_ColHS))).TupleConcat(hv_ColVS))).TupleConcat(hv_ColHV));
                    }
                    hv_Area.Dispose(); hv_Row1.Dispose(); hv_Column1.Dispose(); hv_PointOrder.Dispose();
                    HOperatorSet.AreaCenterXld(ho_ContAll, out hv_Area, out hv_Row1, out hv_Column1,
                        out hv_PointOrder);

                    ho_RegAll.Dispose();
                    HOperatorSet.GenRegionContourXld(ho_ContAll, out ho_RegAll, "filled");
                    ho_RegCorner.Dispose();
                    HOperatorSet.MoveRegion(ho_RegAll, out ho_RegCorner, hv_RowO, hv_ColO);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                    HOperatorSet.ClearMetrologyModel(hv_SlideHandle);
                    hv_Status.Dispose();
                    hv_Status = 0;
                    ho_ImageReduced.Dispose();
                    ho_ImagePart.Dispose();
                    ho_Regions.Dispose();
                    ho_SelectedRegions.Dispose();
                    ho_RegionUnion.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_RegionPanel.Dispose();
                    ho_ContoursOrtho.Dispose();
                    ho_ContourOrtho.Dispose();
                    ho_RegionLines1.Dispose();
                    ho_RegionLines2.Dispose();
                    ho_ContoursSlide.Dispose();
                    ho_ContourSlide.Dispose();
                    ho_ContAll.Dispose();
                    ho_RegAll.Dispose();

                    hv_RowO.Dispose();
                    hv_ColO.Dispose();
                    hv_RowTmp.Dispose();
                    hv_ColTmp.Dispose();
                    hv_LineH.Dispose();
                    hv_LineV.Dispose();
                    hv_P1.Dispose();
                    hv_P2.Dispose();
                    hv_P3.Dispose();
                    hv_P4.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_MetrologyHandle.Dispose();
                    hv_Index.Dispose();
                    hv_Index1.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_MetroH.Dispose();
                    hv_MetroV.Dispose();
                    hv_RowHV.Dispose();
                    hv_ColHV.Dispose();
                    hv_IsOverlapping.Dispose();
                    hv_SlideWidth.Dispose();
                    hv_LineIR.Dispose();
                    hv_LineIC.Dispose();
                    hv_RAngle.Dispose();
                    hv_HomMat2DIdentity.Dispose();
                    hv_HomMat2DRotate.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_SlideHandle.Dispose();
                    hv_MetroS.Dispose();
                    hv_RowHS.Dispose();
                    hv_ColHS.Dispose();
                    hv_RowVS.Dispose();
                    hv_ColVS.Dispose();
                    hv_Row1.Dispose();
                    hv_Column1.Dispose();
                    hv_PointOrder.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_Status.Dispose();
                    hv_Status = -1;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_Regions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionPanel.Dispose();
                ho_ContoursOrtho.Dispose();
                ho_ContourOrtho.Dispose();
                ho_RegionLines1.Dispose();
                ho_RegionLines2.Dispose();
                ho_ContoursSlide.Dispose();
                ho_ContourSlide.Dispose();
                ho_ContAll.Dispose();
                ho_RegAll.Dispose();

                hv_RowO.Dispose();
                hv_ColO.Dispose();
                hv_RowTmp.Dispose();
                hv_ColTmp.Dispose();
                hv_LineH.Dispose();
                hv_LineV.Dispose();
                hv_P1.Dispose();
                hv_P2.Dispose();
                hv_P3.Dispose();
                hv_P4.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_Index1.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_MetroH.Dispose();
                hv_MetroV.Dispose();
                hv_RowHV.Dispose();
                hv_ColHV.Dispose();
                hv_IsOverlapping.Dispose();
                hv_SlideWidth.Dispose();
                hv_LineIR.Dispose();
                hv_LineIC.Dispose();
                hv_RAngle.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DRotate.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
                hv_SlideHandle.Dispose();
                hv_MetroS.Dispose();
                hv_RowHS.Dispose();
                hv_ColHS.Dispose();
                hv_RowVS.Dispose();
                hv_ColVS.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_PointOrder.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }
      public void GetPanelCofIntPoint(HObject ho_image, HObject ho_cornerRegion, HTuple hv_cofRoiL1,
        HTuple hv_cofRoiL2, HTuple hv_minThr, HTuple hv_maxThr, HTuple hv_cofPos, out HTuple hv_cofIntRow,
        out HTuple hv_cofIntCol)
      {




         // Stack for temporary objects 
         HObject[] OTemp = new HObject[20];

         // Local iconic variables 

         HObject ho_cofROI, ho_ImageReduced, ho_Region;
         HObject ho_RegionOpening, ho_RegionClosing, ho_ConnectedRegions;
         HObject ho_panelRegion, ho_RegionTrans, ho_Contours, ho_Rectangle;
         HObject ho_candidateLines, ho_polygon1, ho_polygon2, ho_polygon3;
         HObject ho_polygon4, ho_candidateLinesSorted, ho_cofPanelIntLine;
         HObject ho_Contour;

         // Local control variables 

         HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
         HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
         HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
         HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
         HTuple hv_Length2 = new HTuple(), hv_PointOrder = new HTuple();
         HTuple hv_Row3 = new HTuple(), hv_Col3 = new HTuple();
         HTuple hv_Row4 = new HTuple(), hv_Col4 = new HTuple();
         HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
         HTuple hv_LineParm = new HTuple(), hv_LineRows = new HTuple();
         HTuple hv_LineCols = new HTuple(), hv_Indices = new HTuple();
         // Initialize local and output iconic variables 
         HOperatorSet.GenEmptyObj(out ho_cofROI);
         HOperatorSet.GenEmptyObj(out ho_ImageReduced);
         HOperatorSet.GenEmptyObj(out ho_Region);
         HOperatorSet.GenEmptyObj(out ho_RegionOpening);
         HOperatorSet.GenEmptyObj(out ho_RegionClosing);
         HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
         HOperatorSet.GenEmptyObj(out ho_panelRegion);
         HOperatorSet.GenEmptyObj(out ho_RegionTrans);
         HOperatorSet.GenEmptyObj(out ho_Contours);
         HOperatorSet.GenEmptyObj(out ho_Rectangle);
         HOperatorSet.GenEmptyObj(out ho_candidateLines);
         HOperatorSet.GenEmptyObj(out ho_polygon1);
         HOperatorSet.GenEmptyObj(out ho_polygon2);
         HOperatorSet.GenEmptyObj(out ho_polygon3);
         HOperatorSet.GenEmptyObj(out ho_polygon4);
         HOperatorSet.GenEmptyObj(out ho_candidateLinesSorted);
         HOperatorSet.GenEmptyObj(out ho_cofPanelIntLine);
         HOperatorSet.GenEmptyObj(out ho_Contour);
         hv_cofIntRow = new HTuple();
         hv_cofIntCol = new HTuple();
         try
         {
            //找出 COF 和 Panel 的交接點
            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_image, out hv_Width, out hv_Height);
            //* 計算 ROI
            hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
            HOperatorSet.SmallestRectangle1(ho_cornerRegion, out hv_Row1, out hv_Column1,
                out hv_Row2, out hv_Column2);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_cofROI.Dispose();
               HOperatorSet.GenRectangle1(out ho_cofROI, hv_Row1 - hv_cofRoiL1, hv_Column2 - hv_cofRoiL2,
                   hv_Row1 + hv_cofRoiL1, hv_Column2 + hv_cofRoiL2);
            }
            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(ho_image, ho_cofROI, out ho_ImageReduced);
            //* 切割出 panel 的 Region
            ho_Region.Dispose();
            HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, hv_minThr, hv_maxThr);
            ho_RegionOpening.Dispose();
            HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 3, 3);
            ho_RegionClosing.Dispose();
            HOperatorSet.ClosingRectangle1(ho_RegionOpening, out ho_RegionClosing, 3, 3);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions);
            ho_panelRegion.Dispose();
            HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_panelRegion, "max_area",
                70);
            //* 以 panel region 的右邊線做為 COF 的交接線
            ho_RegionTrans.Dispose();
            HOperatorSet.ShapeTrans(ho_panelRegion, out ho_RegionTrans, "rectangle2");
            ho_Contours.Dispose();
            HOperatorSet.GenContourRegionXld(ho_RegionTrans, out ho_Contours, "border");
            hv_Row2.Dispose(); hv_Column2.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose(); hv_PointOrder.Dispose();
            HOperatorSet.FitRectangle2ContourXld(ho_Contours, "regression", -1, 0, 0, 3,
                2, out hv_Row2, out hv_Column2, out hv_Phi, out hv_Length1, out hv_Length2,
                out hv_PointOrder);
            ho_Rectangle.Dispose();
            HOperatorSet.GenRectangle2ContourXld(out ho_Rectangle, hv_Row2, hv_Column2,
                hv_Phi, hv_Length1, hv_Length2);
            hv_Row3.Dispose(); hv_Col3.Dispose();
            HOperatorSet.GetContourXld(ho_Rectangle, out hv_Row3, out hv_Col3);

            //* * 選出右側邊線
            ho_candidateLines.Dispose();
            HOperatorSet.GenEmptyObj(out ho_candidateLines);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_polygon1.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_polygon1, hv_Row3.TupleSelectRange(
                   0, 1), hv_Col3.TupleSelectRange(0, 1));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_polygon2.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_polygon2, hv_Row3.TupleSelectRange(
                   1, 2), hv_Col3.TupleSelectRange(1, 2));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_polygon3.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_polygon3, hv_Row3.TupleSelectRange(
                   2, 3), hv_Col3.TupleSelectRange(2, 3));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_polygon4.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_polygon4, hv_Row3.TupleSelectRange(
                   3, 4), hv_Col3.TupleSelectRange(3, 4));
            }

            ho_candidateLines.Dispose();
            HOperatorSet.ConcatObj(ho_polygon1, ho_polygon2, out ho_candidateLines);
            {
               HObject ExpTmpOutVar_0;
               HOperatorSet.ConcatObj(ho_candidateLines, ho_polygon3, out ExpTmpOutVar_0);
               ho_candidateLines.Dispose();
               ho_candidateLines = ExpTmpOutVar_0;
            }
            {
               HObject ExpTmpOutVar_0;
               HOperatorSet.ConcatObj(ho_candidateLines, ho_polygon4, out ExpTmpOutVar_0);
               ho_candidateLines.Dispose();
               ho_candidateLines = ExpTmpOutVar_0;
            }
            ho_candidateLinesSorted.Dispose();
            HOperatorSet.SortContoursXld(ho_candidateLines, out ho_candidateLinesSorted,
                "upper_left", "false", "column");
            ho_cofPanelIntLine.Dispose();
            HOperatorSet.SelectObj(ho_candidateLinesSorted, out ho_cofPanelIntLine, 1);

            //* 精準定位右側邊線
            hv_Row4.Dispose(); hv_Col4.Dispose();
            HOperatorSet.GetContourXld(ho_cofPanelIntLine, out hv_Row4, out hv_Col4);
            hv_MetrologyHandle.Dispose();
            HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               hv_Index.Dispose();
               HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_Row4.TupleSelect(
                   0), hv_Col4.TupleSelect(0), hv_Row4.TupleSelect(1), hv_Col4.TupleSelect(
                   1), 20, 5, 1, 30, new HTuple(), new HTuple(), out hv_Index);
            }
            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                1);
            HOperatorSet.ApplyMetrologyModel(ho_image, hv_MetrologyHandle);
            hv_LineParm.Dispose();
            HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all",
                "result_type", ( ( ( new HTuple("row_begin") ).TupleConcat("row_end") ).TupleConcat(
                "column_begin") ).TupleConcat("column_end"), out hv_LineParm);
            ho_Contour.Dispose();
            HOperatorSet.GetMetrologyObjectResultContour(out ho_Contour, hv_MetrologyHandle,
                hv_Index, "all", 1.5);
            HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

            hv_LineRows.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               hv_LineRows = new HTuple();
               hv_LineRows = hv_LineRows.TupleConcat(hv_Row4.TupleSelect(
                   0));
               hv_LineRows = hv_LineRows.TupleConcat(hv_Row4.TupleSelect(1));
            }
            hv_LineCols.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               hv_LineCols = new HTuple();
               hv_LineCols = hv_LineCols.TupleConcat(hv_LineParm.TupleSelect(
                   2));
               hv_LineCols = hv_LineCols.TupleConcat(hv_LineParm.TupleSelect(
                   3));
            }

            hv_Indices.Dispose();
            HOperatorSet.TupleSortIndex(hv_LineRows, out hv_Indices);
            if ((int) ( new HTuple(hv_cofPos.TupleEqual("top")) ) != 0)
            {
               hv_cofIntRow.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_cofIntRow = hv_LineRows.TupleSelect(
                      hv_Indices.TupleSelect(0));
               }
               hv_cofIntCol.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_cofIntCol = hv_LineCols.TupleSelect(
                      hv_Indices.TupleSelect(0));
               }
            }
            else
            {
               hv_cofIntRow.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_cofIntRow = hv_LineRows.TupleSelect(
                      hv_Indices.TupleSelect(( new HTuple(hv_Indices.TupleLength()) ) - 1));
               }
               hv_cofIntCol.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_cofIntCol = hv_LineCols.TupleSelect(
                      hv_Indices.TupleSelect(( new HTuple(hv_Indices.TupleLength()) ) - 1));
               }
            }

            ho_cofROI.Dispose();
            ho_ImageReduced.Dispose();
            ho_Region.Dispose();
            ho_RegionOpening.Dispose();
            ho_RegionClosing.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_panelRegion.Dispose();
            ho_RegionTrans.Dispose();
            ho_Contours.Dispose();
            ho_Rectangle.Dispose();
            ho_candidateLines.Dispose();
            ho_polygon1.Dispose();
            ho_polygon2.Dispose();
            ho_polygon3.Dispose();
            ho_polygon4.Dispose();
            ho_candidateLinesSorted.Dispose();
            ho_cofPanelIntLine.Dispose();
            ho_Contour.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_Row1.Dispose();
            hv_Column1.Dispose();
            hv_Row2.Dispose();
            hv_Column2.Dispose();
            hv_Phi.Dispose();
            hv_Length1.Dispose();
            hv_Length2.Dispose();
            hv_PointOrder.Dispose();
            hv_Row3.Dispose();
            hv_Col3.Dispose();
            hv_Row4.Dispose();
            hv_Col4.Dispose();
            hv_MetrologyHandle.Dispose();
            hv_Index.Dispose();
            hv_LineParm.Dispose();
            hv_LineRows.Dispose();
            hv_LineCols.Dispose();
            hv_Indices.Dispose();

            return;
         }
         catch (HalconException HDevExpDefaultException)
         {
            ho_cofROI.Dispose();
            ho_ImageReduced.Dispose();
            ho_Region.Dispose();
            ho_RegionOpening.Dispose();
            ho_RegionClosing.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_panelRegion.Dispose();
            ho_RegionTrans.Dispose();
            ho_Contours.Dispose();
            ho_Rectangle.Dispose();
            ho_candidateLines.Dispose();
            ho_polygon1.Dispose();
            ho_polygon2.Dispose();
            ho_polygon3.Dispose();
            ho_polygon4.Dispose();
            ho_candidateLinesSorted.Dispose();
            ho_cofPanelIntLine.Dispose();
            ho_Contour.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_Row1.Dispose();
            hv_Column1.Dispose();
            hv_Row2.Dispose();
            hv_Column2.Dispose();
            hv_Phi.Dispose();
            hv_Length1.Dispose();
            hv_Length2.Dispose();
            hv_PointOrder.Dispose();
            hv_Row3.Dispose();
            hv_Col3.Dispose();
            hv_Row4.Dispose();
            hv_Col4.Dispose();
            hv_MetrologyHandle.Dispose();
            hv_Index.Dispose();
            hv_LineParm.Dispose();
            hv_LineRows.Dispose();
            hv_LineCols.Dispose();
            hv_Indices.Dispose();

            throw HDevExpDefaultException;
         }
      }
      public void GenRegionInspect(HObject ho_image, HObject ho_cornerRT, HObject ho_cornerRD,
    out HObject ho_regionInspect, HTuple hv_cofRoiL1, HTuple hv_cofRoiL2, HTuple hv_minThr,
    HTuple hv_maxThr, HTuple hv_interDist)
      {




         // Stack for temporary objects 
         HObject[] OTemp = new HObject[20];

         // Local iconic variables 

         HObject ho_RTSlashLine, ho_RDSlashLine, ho_RTHorLine;
         HObject ho_RDHorLine, ho_IntRTDVer, ho_OutRTDVer, ho_tempCont;
         HObject ho_UnionContours, ho_Excluderegion;

         // Local control variables 

         HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
         HTuple hv_cofRTIntRow = new HTuple(), hv_cofRTIntCol = new HTuple();
         HTuple hv_cofRDIntRow = new HTuple(), hv_cofRDIntCol = new HTuple();
         // Initialize local and output iconic variables 
         HOperatorSet.GenEmptyObj(out ho_regionInspect);
         HOperatorSet.GenEmptyObj(out ho_RTSlashLine);
         HOperatorSet.GenEmptyObj(out ho_RDSlashLine);
         HOperatorSet.GenEmptyObj(out ho_RTHorLine);
         HOperatorSet.GenEmptyObj(out ho_RDHorLine);
         HOperatorSet.GenEmptyObj(out ho_IntRTDVer);
         HOperatorSet.GenEmptyObj(out ho_OutRTDVer);
         HOperatorSet.GenEmptyObj(out ho_tempCont);
         HOperatorSet.GenEmptyObj(out ho_UnionContours);
         HOperatorSet.GenEmptyObj(out ho_Excluderegion);
         try
         {
            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_image, out hv_Width, out hv_Height);

            hv_cofRTIntRow.Dispose(); hv_cofRTIntCol.Dispose();
            GetPanelCofIntPoint(ho_image, ho_cornerRT, hv_cofRoiL1, hv_cofRoiL2, hv_minThr,
                hv_maxThr, "top", out hv_cofRTIntRow, out hv_cofRTIntCol);
            hv_cofRDIntRow.Dispose(); hv_cofRDIntCol.Dispose();
            GetPanelCofIntPoint(ho_image, ho_cornerRD, hv_cofRoiL1, hv_cofRoiL2, hv_minThr,
                hv_maxThr, "bottom", out hv_cofRDIntRow, out hv_cofRDIntCol);

            //* 內縮斜切線
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_RTSlashLine.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_RTSlashLine, ( ( hv_cofRTIntRow - hv_interDist ) ).TupleConcat(
                   hv_cofRTIntRow + hv_interDist), ( ( hv_cofRTIntCol + hv_interDist ) ).TupleConcat(
                   hv_cofRTIntCol - hv_interDist));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_RDSlashLine.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_RDSlashLine, ( ( hv_cofRDIntRow + hv_interDist ) ).TupleConcat(
                   hv_cofRDIntRow - hv_interDist), ( ( hv_cofRDIntCol + hv_interDist ) ).TupleConcat(
                   hv_cofRDIntCol - hv_interDist));
            }

            //* 水平延伸線
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_RTHorLine.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_RTHorLine, ( ( hv_cofRTIntRow - hv_interDist ) ).TupleConcat(
                   hv_cofRTIntRow - hv_interDist), ( ( hv_cofRTIntCol + hv_interDist ) ).TupleConcat(
                   hv_Width - 1));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_RDHorLine.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_RDHorLine, ( ( hv_cofRDIntRow + hv_interDist ) ).TupleConcat(
                   hv_cofRDIntRow + hv_interDist), ( ( hv_cofRDIntCol + hv_interDist ) ).TupleConcat(
                   hv_Width - 1));
            }


            //* RT & RD 內縮連接線
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_IntRTDVer.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_IntRTDVer, ( ( hv_cofRTIntRow + hv_interDist ) ).TupleConcat(
                   hv_cofRDIntRow - hv_interDist), ( ( hv_cofRTIntCol - hv_interDist ) ).TupleConcat(
                   hv_cofRDIntCol - hv_interDist));
            }
            //* RT & RD 外部連接線
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_OutRTDVer.Dispose();
               HOperatorSet.GenContourPolygonXld(out ho_OutRTDVer, ( ( hv_cofRTIntRow - hv_interDist ) ).TupleConcat(
                   hv_cofRDIntRow + hv_interDist), ( ( hv_Width - 1 ) ).TupleConcat(hv_Width - 1));
            }


            ho_tempCont.Dispose();
            HOperatorSet.GenEmptyObj(out ho_tempCont);
            ho_tempCont.Dispose();
            HOperatorSet.ConcatObj(ho_RTSlashLine, ho_RDSlashLine, out ho_tempCont);
            {
               HObject ExpTmpOutVar_0;
               HOperatorSet.ConcatObj(ho_tempCont, ho_RTHorLine, out ExpTmpOutVar_0);
               ho_tempCont.Dispose();
               ho_tempCont = ExpTmpOutVar_0;
            }
            {
               HObject ExpTmpOutVar_0;
               HOperatorSet.ConcatObj(ho_tempCont, ho_RDHorLine, out ExpTmpOutVar_0);
               ho_tempCont.Dispose();
               ho_tempCont = ExpTmpOutVar_0;
            }
            {
               HObject ExpTmpOutVar_0;
               HOperatorSet.ConcatObj(ho_tempCont, ho_IntRTDVer, out ExpTmpOutVar_0);
               ho_tempCont.Dispose();
               ho_tempCont = ExpTmpOutVar_0;
            }
            {
               HObject ExpTmpOutVar_0;
               HOperatorSet.ConcatObj(ho_tempCont, ho_OutRTDVer, out ExpTmpOutVar_0);
               ho_tempCont.Dispose();
               ho_tempCont = ExpTmpOutVar_0;
            }
            ho_UnionContours.Dispose();
            HOperatorSet.UnionAdjacentContoursXld(ho_tempCont, out ho_UnionContours, 10,
                1, "attr_keep");
            ho_Excluderegion.Dispose();
            HOperatorSet.GenRegionContourXld(ho_UnionContours, out ho_Excluderegion, "filled");

            ho_regionInspect.Dispose();
            HOperatorSet.Difference(ho_image, ho_Excluderegion, out ho_regionInspect);
            ho_RTSlashLine.Dispose();
            ho_RDSlashLine.Dispose();
            ho_RTHorLine.Dispose();
            ho_RDHorLine.Dispose();
            ho_IntRTDVer.Dispose();
            ho_OutRTDVer.Dispose();
            ho_tempCont.Dispose();
            ho_UnionContours.Dispose();
            ho_Excluderegion.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_cofRTIntRow.Dispose();
            hv_cofRTIntCol.Dispose();
            hv_cofRDIntRow.Dispose();
            hv_cofRDIntCol.Dispose();

            return;
         }
         catch (HalconException HDevExpDefaultException)
         {
            ho_RTSlashLine.Dispose();
            ho_RDSlashLine.Dispose();
            ho_RTHorLine.Dispose();
            ho_RDHorLine.Dispose();
            ho_IntRTDVer.Dispose();
            ho_OutRTDVer.Dispose();
            ho_tempCont.Dispose();
            ho_UnionContours.Dispose();
            ho_Excluderegion.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_cofRTIntRow.Dispose();
            hv_cofRTIntCol.Dispose();
            hv_cofRDIntRow.Dispose();
            hv_cofRDIntCol.Dispose();

            throw HDevExpDefaultException;
         }
      }

      public void FindChipping(HObject ho_Image, out HObject ho_Boundary, out HObject ho_RegionsResult,
      out HObject ho_GoldenPanel, HTuple hv_DistToRefLine, HTuple hv_THSChipping,
      HTuple hv_THSBali, HTuple hv_AreaChipping, HTuple hv_HeightChipping, HTuple hv_WidthChipping,
      HTuple hv_AreaBali, out HTuple hv_Status)
      {




         // Local iconic variables 

         HObject ho_ImagePart, ho_RegIgnore1, ho_ImagePart2;
         HObject ho_RegIgnore2, ho_RegIgnore, ho_PanelBoundary, ho_Cross;
         HObject ho_RegionClosing, ho_Rectangle, ho_ROIRT, ho_ContH;
         HObject ho_ContV, ho_ContS, ho_CornerRT, ho_ROIRD, ho_CornerRD;
         HObject ho_RegionInspect, ho_RegionDifference, ho_RegionOpening;
         HObject ho_ChippingCandidate, ho_ChippingConnection, ho_ChippingResult;
         HObject ho_RegionDifference1, ho_RegionOpening1, ho_BaliCandidate;
         HObject ho_BaliConnection, ho_BaliResult, ho_GoldenBoundary;
         HObject ho_RegionLines;

         // Local control variables 

         HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
         HTuple hv_Rows = new HTuple(), hv_Cols = new HTuple();
         HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
         HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
         HTuple hv_RectL = new HTuple(), hv_RowRT = new HTuple();
         HTuple hv_ColRT = new HTuple(), hv_DistH = new HTuple();
         HTuple hv_DistV = new HTuple(), hv_DistS = new HTuple();
         HTuple hv_Area = new HTuple(), hv_StatusRT = new HTuple();
         HTuple hv_RowRD = new HTuple(), hv_ColRD = new HTuple();
         HTuple hv_StatusRD = new HTuple();
         // Initialize local and output iconic variables 
         HOperatorSet.GenEmptyObj(out ho_Boundary);
         HOperatorSet.GenEmptyObj(out ho_RegionsResult);
         HOperatorSet.GenEmptyObj(out ho_GoldenPanel);
         HOperatorSet.GenEmptyObj(out ho_ImagePart);
         HOperatorSet.GenEmptyObj(out ho_RegIgnore1);
         HOperatorSet.GenEmptyObj(out ho_ImagePart2);
         HOperatorSet.GenEmptyObj(out ho_RegIgnore2);
         HOperatorSet.GenEmptyObj(out ho_RegIgnore);
         HOperatorSet.GenEmptyObj(out ho_PanelBoundary);
         HOperatorSet.GenEmptyObj(out ho_Cross);
         HOperatorSet.GenEmptyObj(out ho_RegionClosing);
         HOperatorSet.GenEmptyObj(out ho_Rectangle);
         HOperatorSet.GenEmptyObj(out ho_ROIRT);
         HOperatorSet.GenEmptyObj(out ho_ContH);
         HOperatorSet.GenEmptyObj(out ho_ContV);
         HOperatorSet.GenEmptyObj(out ho_ContS);
         HOperatorSet.GenEmptyObj(out ho_CornerRT);
         HOperatorSet.GenEmptyObj(out ho_ROIRD);
         HOperatorSet.GenEmptyObj(out ho_CornerRD);
         HOperatorSet.GenEmptyObj(out ho_RegionInspect);
         HOperatorSet.GenEmptyObj(out ho_RegionDifference);
         HOperatorSet.GenEmptyObj(out ho_RegionOpening);
         HOperatorSet.GenEmptyObj(out ho_ChippingCandidate);
         HOperatorSet.GenEmptyObj(out ho_ChippingConnection);
         HOperatorSet.GenEmptyObj(out ho_ChippingResult);
         HOperatorSet.GenEmptyObj(out ho_RegionDifference1);
         HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
         HOperatorSet.GenEmptyObj(out ho_BaliCandidate);
         HOperatorSet.GenEmptyObj(out ho_BaliConnection);
         HOperatorSet.GenEmptyObj(out ho_BaliResult);
         HOperatorSet.GenEmptyObj(out ho_GoldenBoundary);
         HOperatorSet.GenEmptyObj(out ho_RegionLines);
         hv_Status = new HTuple();
         try
         {
            hv_Status.Dispose();
            hv_Status = 0;

            //找到panel的四個角點& golden panel
            //20220329 for條文狀背景
            //用亮threshold+convex動態製造golden panel, 藉以篩掉落在golden panel外的瑕疵(ex: 條文黑被當成chipping)




            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

            //找到失效區(目前是兩條線)，進行後續bypass
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_ImagePart.Dispose();
               HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart, 0, 0, 1000, hv_Width - 1);
            }
            ho_RegIgnore1.Dispose();
            GenIgnoreRegion(ho_ImagePart, out ho_RegIgnore1, hv_Height);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_ImagePart2.Dispose();
               HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart2, hv_Height - 1001, 0,
                   hv_Height - 1, hv_Width - 1);
            }
            ho_RegIgnore2.Dispose();
            GenIgnoreRegion(ho_ImagePart2, out ho_RegIgnore2, hv_Height);
            ho_RegIgnore.Dispose();
            HOperatorSet.Union2(ho_RegIgnore1, ho_RegIgnore2, out ho_RegIgnore);
            //* 取得 panel 的 Region 和 不含 PCB，純 panel 的 四角邊角座標
            //* (4個邊角定位不太準)(但只是做 ROI 用)
            ho_PanelBoundary.Dispose(); hv_Rows.Dispose(); hv_Cols.Dispose(); hv_Status.Dispose();
            GetCornerOfPanel(ho_Image, out ho_PanelBoundary, out hv_Rows, out hv_Cols,
                out hv_Status);
            ho_Cross.Dispose();
            HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Rows, hv_Cols, 600, 0.785398);
            if ((int) ( new HTuple(hv_Status.TupleNotEqual(0)) ) != 0)
            {
               ho_ImagePart.Dispose();
               ho_RegIgnore1.Dispose();
               ho_ImagePart2.Dispose();
               ho_RegIgnore2.Dispose();
               ho_RegIgnore.Dispose();
               ho_PanelBoundary.Dispose();
               ho_Cross.Dispose();
               ho_RegionClosing.Dispose();
               ho_Rectangle.Dispose();
               ho_ROIRT.Dispose();
               ho_ContH.Dispose();
               ho_ContV.Dispose();
               ho_ContS.Dispose();
               ho_CornerRT.Dispose();
               ho_ROIRD.Dispose();
               ho_CornerRD.Dispose();
               ho_RegionInspect.Dispose();
               ho_RegionDifference.Dispose();
               ho_RegionOpening.Dispose();
               ho_ChippingCandidate.Dispose();
               ho_ChippingConnection.Dispose();
               ho_ChippingResult.Dispose();
               ho_RegionDifference1.Dispose();
               ho_RegionOpening1.Dispose();
               ho_BaliCandidate.Dispose();
               ho_BaliConnection.Dispose();
               ho_BaliResult.Dispose();
               ho_GoldenBoundary.Dispose();
               ho_RegionLines.Dispose();

               hv_Width.Dispose();
               hv_Height.Dispose();
               hv_Rows.Dispose();
               hv_Cols.Dispose();
               hv_Row1.Dispose();
               hv_Col1.Dispose();
               hv_Row2.Dispose();
               hv_Col2.Dispose();
               hv_RectL.Dispose();
               hv_RowRT.Dispose();
               hv_ColRT.Dispose();
               hv_DistH.Dispose();
               hv_DistV.Dispose();
               hv_DistS.Dispose();
               hv_Area.Dispose();
               hv_StatusRT.Dispose();
               hv_RowRD.Dispose();
               hv_ColRD.Dispose();
               hv_StatusRD.Dispose();

               return;
            }

            //製造 Golden Sample
            //* 大closing填chipping
            ho_RegionClosing.Dispose();
            HOperatorSet.ClosingRectangle1(ho_PanelBoundary, out ho_RegionClosing, 50,
                50);
            //* 大opening消掉bali
            ho_GoldenPanel.Dispose();
            HOperatorSet.OpeningRectangle1(ho_RegionClosing, out ho_GoldenPanel, 50, 50);

            //找左側角點


            hv_Row1.Dispose(); hv_Col1.Dispose(); hv_Row2.Dispose(); hv_Col2.Dispose();
            HOperatorSet.SmallestRectangle1(ho_GoldenPanel, out hv_Row1, out hv_Col1, out hv_Row2,
                out hv_Col2);
            ho_Rectangle.Dispose();
            HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row1, hv_Col1, hv_Row2, hv_Col2);


            //用COF邊找細頂點，找不到的話直接用rect1的結果
            hv_RectL.Dispose();
            hv_RectL = 200;
            //右上 （在右上邊角產生一 rec1 ROI)
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_ROIRT.Dispose();
               HOperatorSet.GenRectangle1(out ho_ROIRT, ( hv_Rows.TupleSelect(0) ) - hv_RectL,
                   ( hv_Cols.TupleSelect(0) ) - hv_RectL, ( hv_Rows.TupleSelect(0) ) + hv_RectL, ( hv_Cols.TupleSelect(
                   0) ) + hv_RectL);
            }
            //* 輸出邊角的 水平邊/垂直邊/斜邊/導角Region
            ho_ContH.Dispose(); ho_ContV.Dispose(); ho_ContS.Dispose(); ho_CornerRT.Dispose(); hv_RowRT.Dispose(); hv_ColRT.Dispose(); hv_DistH.Dispose(); hv_DistV.Dispose(); hv_DistS.Dispose(); hv_Area.Dispose(); hv_StatusRT.Dispose();
            DetectCorner(ho_Image, ho_ROIRT, out ho_ContH, out ho_ContV, out ho_ContS,
                out ho_CornerRT, 0, out hv_RowRT, out hv_ColRT, out hv_DistH, out hv_DistV,
                out hv_DistS, out hv_Area, out hv_StatusRT);
            //右下 （在右下邊角產生一 rec1 ROI）
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_ROIRD.Dispose();
               HOperatorSet.GenRectangle1(out ho_ROIRD, ( hv_Rows.TupleSelect(3) ) - hv_RectL,
                   ( hv_Cols.TupleSelect(3) ) - hv_RectL, ( hv_Rows.TupleSelect(3) ) + hv_RectL, ( hv_Cols.TupleSelect(
                   3) ) + hv_RectL);
            }
            ho_ContH.Dispose(); ho_ContV.Dispose(); ho_ContS.Dispose(); ho_CornerRD.Dispose(); hv_RowRD.Dispose(); hv_ColRD.Dispose(); hv_DistH.Dispose(); hv_DistV.Dispose(); hv_DistS.Dispose(); hv_Area.Dispose(); hv_StatusRD.Dispose();
            DetectCorner(ho_Image, ho_ROIRD, out ho_ContH, out ho_ContV, out ho_ContS,
                out ho_CornerRD, 3, out hv_RowRD, out hv_ColRD, out hv_DistH, out hv_DistV,
                out hv_DistS, out hv_Area, out hv_StatusRD);

            //Rows,Cols 是粗捉4個邊角的座標
            if ((int) ( ( new HTuple(hv_StatusRT.TupleNotEqual(0)) ).TupleOr(new HTuple(hv_StatusRD.TupleNotEqual(
                0))) ) != 0)
            {
               hv_RowRT.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_RowRT = hv_Rows.TupleSelect(
                      0);
               }
               hv_ColRT.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_ColRT = hv_Cols.TupleSelect(
                      0);
               }
               hv_RowRD.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_RowRD = hv_Rows.TupleSelect(
                      3);
               }
               hv_ColRD.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_ColRD = hv_Cols.TupleSelect(
                      3);
               }
            }


            //* 取得右側角點連線的角度（法向量）
            //radAAA := atan(abs(ColRD-ColRT)/abs(RowRD-RowRT))
            //* 產生出可切割 PCB 板的直線，再來排除 PCB 區域
            //* Cols[1] 是 panel 左上角點 column 座標
            //* DistToRefLine 是像素距離
            //gen_region_hline (RegionLine, radAAA, Cols[1]+DistToRefLine)

            //全圖減掉Line Region，大面積的即為要檢區
            //difference (Image, RegionLine, RegionSplit)
            //connection (RegionSplit, ConnectedRegions)
            //select_shape_std (ConnectedRegions, RegionInspect, 'max_area', 70)

            //* 產生PCB板側的 檢測排除區域
            //difference (Image, RegionInspect, PcbRec1)
            //reduce_domain (Image, PcbRec1, PcbRec1Reduced)
            //threshold (PcbRec1Reduced, PcbNullRegion, 200, 255)
            //opening_rectangle1 (PcbNullRegion, RegionOpening2, 32, 32)
            //connection (RegionOpening2, ConnectedRegions1)
            //select_shape (RegionOpening2, SelectedRegions, 'area', 'and', 100000, 9e9)
            //union1 (SelectedRegions, RegionUnion)
            //shape_trans (RegionUnion, RegionTrans, 'rectangle2')
            //dilation_rectangle1 (RegionTrans, ExcludeRegion, 125, 11)

            //取得 chip 檢測區域
            ho_RegionInspect.Dispose();
            GenRegionInspect(ho_Image, ho_CornerRT, ho_CornerRD, out ho_RegionInspect,
                40, 40, 170, 255, 50);


            //檢Chipping
            ho_RegionDifference.Dispose();
            HOperatorSet.Difference(ho_GoldenPanel, ho_PanelBoundary, out ho_RegionDifference
                );
            ho_RegionOpening.Dispose();
            HOperatorSet.OpeningCircle(ho_RegionDifference, out ho_RegionOpening, 1);
            ho_ChippingCandidate.Dispose();
            HOperatorSet.Intersection(ho_RegionOpening, ho_RegionInspect, out ho_ChippingCandidate
                );
            ho_ChippingConnection.Dispose();
            HOperatorSet.Connection(ho_ChippingCandidate, out ho_ChippingConnection);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_ChippingResult.Dispose();
               HOperatorSet.SelectShape(ho_ChippingConnection, out ho_ChippingResult, ( ( new HTuple("area") ).TupleConcat(
                   "height") ).TupleConcat("width"), "and", ( ( hv_AreaChipping.TupleConcat(hv_HeightChipping) ) ).TupleConcat(
                   hv_WidthChipping), ( ( new HTuple(9e9) ).TupleConcat(9e9) ).TupleConcat(9e9));
            }
            //
            //count_obj (ChippingCandidate2, ChippingCandidateNumber)
            //gen_empty_obj (ChippingResult)
            //for I := 1 to ChippingCandidateNumber by 1
            //select_obj (ChippingCandidate2, ChippingSelected, I)
            //intersection (ChippingSelected, ExcludeRegion, RegionIntersection)
            //area_center (RegionIntersection, Area1, Row, Column)
            //if (Area1=0)
            //concat_obj (ChippingResult, ChippingSelected, ChippingResult)
            //endif
            //endfor

            //檢Bali
            ho_RegionDifference1.Dispose();
            HOperatorSet.Difference(ho_PanelBoundary, ho_GoldenPanel, out ho_RegionDifference1
                );
            ho_RegionOpening1.Dispose();
            HOperatorSet.OpeningCircle(ho_RegionDifference1, out ho_RegionOpening1, 1);
            ho_BaliCandidate.Dispose();
            HOperatorSet.Intersection(ho_RegionOpening1, ho_RegionInspect, out ho_BaliCandidate
                );
            ho_BaliConnection.Dispose();
            HOperatorSet.Connection(ho_BaliCandidate, out ho_BaliConnection);
            ho_BaliResult.Dispose();
            HOperatorSet.SelectShape(ho_BaliConnection, out ho_BaliResult, "area", "and",
                hv_AreaBali, 9e9);

            //count_obj (BaliCandidate2, BaliCandidateNumber)
            //gen_empty_obj (BaliResult)
            //for I := 1 to BaliCandidateNumber by 1
            //select_obj (BaliCandidate2, BaliSelected, I)
            //intersection (BaliSelected, ExcludeRegion, RegionIntersection)
            //area_center (RegionIntersection, Area1, Row, Column)
            //if (Area1=0)
            //concat_obj (BaliResult, BaliSelected, BaliResult)
            //endif
            //endfor

            //顯示Panel邊界
            ho_GoldenBoundary.Dispose();
            HOperatorSet.Boundary(ho_GoldenPanel, out ho_GoldenBoundary, "outer");
            ho_RegionLines.Dispose();
            HOperatorSet.Intersection(ho_GoldenBoundary, ho_RegionInspect, out ho_RegionLines
                );
            ho_Boundary.Dispose();
            HOperatorSet.GenContourRegionXld(ho_RegionLines, out ho_Boundary, "center");

            ho_RegionsResult.Dispose();
            HOperatorSet.Union2(ho_ChippingResult, ho_BaliResult, out ho_RegionsResult);
            ho_ImagePart.Dispose();
            ho_RegIgnore1.Dispose();
            ho_ImagePart2.Dispose();
            ho_RegIgnore2.Dispose();
            ho_RegIgnore.Dispose();
            ho_PanelBoundary.Dispose();
            ho_Cross.Dispose();
            ho_RegionClosing.Dispose();
            ho_Rectangle.Dispose();
            ho_ROIRT.Dispose();
            ho_ContH.Dispose();
            ho_ContV.Dispose();
            ho_ContS.Dispose();
            ho_CornerRT.Dispose();
            ho_ROIRD.Dispose();
            ho_CornerRD.Dispose();
            ho_RegionInspect.Dispose();
            ho_RegionDifference.Dispose();
            ho_RegionOpening.Dispose();
            ho_ChippingCandidate.Dispose();
            ho_ChippingConnection.Dispose();
            ho_ChippingResult.Dispose();
            ho_RegionDifference1.Dispose();
            ho_RegionOpening1.Dispose();
            ho_BaliCandidate.Dispose();
            ho_BaliConnection.Dispose();
            ho_BaliResult.Dispose();
            ho_GoldenBoundary.Dispose();
            ho_RegionLines.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_Rows.Dispose();
            hv_Cols.Dispose();
            hv_Row1.Dispose();
            hv_Col1.Dispose();
            hv_Row2.Dispose();
            hv_Col2.Dispose();
            hv_RectL.Dispose();
            hv_RowRT.Dispose();
            hv_ColRT.Dispose();
            hv_DistH.Dispose();
            hv_DistV.Dispose();
            hv_DistS.Dispose();
            hv_Area.Dispose();
            hv_StatusRT.Dispose();
            hv_RowRD.Dispose();
            hv_ColRD.Dispose();
            hv_StatusRD.Dispose();

            return;

         }
         catch (HalconException HDevExpDefaultException)
         {
            ho_ImagePart.Dispose();
            ho_RegIgnore1.Dispose();
            ho_ImagePart2.Dispose();
            ho_RegIgnore2.Dispose();
            ho_RegIgnore.Dispose();
            ho_PanelBoundary.Dispose();
            ho_Cross.Dispose();
            ho_RegionClosing.Dispose();
            ho_Rectangle.Dispose();
            ho_ROIRT.Dispose();
            ho_ContH.Dispose();
            ho_ContV.Dispose();
            ho_ContS.Dispose();
            ho_CornerRT.Dispose();
            ho_ROIRD.Dispose();
            ho_CornerRD.Dispose();
            ho_RegionInspect.Dispose();
            ho_RegionDifference.Dispose();
            ho_RegionOpening.Dispose();
            ho_ChippingCandidate.Dispose();
            ho_ChippingConnection.Dispose();
            ho_ChippingResult.Dispose();
            ho_RegionDifference1.Dispose();
            ho_RegionOpening1.Dispose();
            ho_BaliCandidate.Dispose();
            ho_BaliConnection.Dispose();
            ho_BaliResult.Dispose();
            ho_GoldenBoundary.Dispose();
            ho_RegionLines.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_Rows.Dispose();
            hv_Cols.Dispose();
            hv_Row1.Dispose();
            hv_Col1.Dispose();
            hv_Row2.Dispose();
            hv_Col2.Dispose();
            hv_RectL.Dispose();
            hv_RowRT.Dispose();
            hv_ColRT.Dispose();
            hv_DistH.Dispose();
            hv_DistV.Dispose();
            hv_DistS.Dispose();
            hv_Area.Dispose();
            hv_StatusRT.Dispose();
            hv_RowRD.Dispose();
            hv_ColRD.Dispose();
            hv_StatusRD.Dispose();

            throw HDevExpDefaultException;
         }
      }
      //public void FindChipping(HObject ho_Image, out HObject ho_Boundary, out HObject ho_RegionsResult,
      //out HObject ho_GoldenPanel, HTuple hv_DistToRefLine, HTuple hv_THSChipping,
      //HTuple hv_THSBali, HTuple hv_AreaChipping, HTuple hv_AreaBali, out HTuple hv_Status)
      //{




      //   // Local iconic variables 

      //   HObject ho_ImagePart, ho_RegIgnore1, ho_ImagePart2;
      //   HObject ho_RegIgnore2, ho_RegIgnore, ho_PanelBoundary, ho_Cross;
      //   HObject ho_RegionClosing, ho_Rectangle, ho_ROIRT, ho_ContH;
      //   HObject ho_ContV, ho_ContS, ho_CornerRT, ho_ROIRD, ho_CornerRD;
      //   HObject ho_RegionInspect, ho_RegionDifference, ho_RegionOpening;
      //   HObject ho_ChippingCandidate, ho_ChippingConnection, ho_ChippingResult;
      //   HObject ho_RegionDifference1, ho_RegionOpening1, ho_BaliCandidate;
      //   HObject ho_BaliConnection, ho_BaliResult, ho_GoldenBoundary;
      //   HObject ho_RegionLines;

      //   // Local control variables 

      //   HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
      //   HTuple hv_Rows = new HTuple(), hv_Cols = new HTuple();
      //   HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
      //   HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
      //   HTuple hv_RectL = new HTuple(), hv_RowRT = new HTuple();
      //   HTuple hv_ColRT = new HTuple(), hv_DistH = new HTuple();
      //   HTuple hv_DistV = new HTuple(), hv_DistS = new HTuple();
      //   HTuple hv_Area = new HTuple(), hv_StatusRT = new HTuple();
      //   HTuple hv_RowRD = new HTuple(), hv_ColRD = new HTuple();
      //   HTuple hv_StatusRD = new HTuple();
      //   // Initialize local and output iconic variables 
      //   HOperatorSet.GenEmptyObj(out ho_Boundary);
      //   HOperatorSet.GenEmptyObj(out ho_RegionsResult);
      //   HOperatorSet.GenEmptyObj(out ho_GoldenPanel);
      //   HOperatorSet.GenEmptyObj(out ho_ImagePart);
      //   HOperatorSet.GenEmptyObj(out ho_RegIgnore1);
      //   HOperatorSet.GenEmptyObj(out ho_ImagePart2);
      //   HOperatorSet.GenEmptyObj(out ho_RegIgnore2);
      //   HOperatorSet.GenEmptyObj(out ho_RegIgnore);
      //   HOperatorSet.GenEmptyObj(out ho_PanelBoundary);
      //   HOperatorSet.GenEmptyObj(out ho_Cross);
      //   HOperatorSet.GenEmptyObj(out ho_RegionClosing);
      //   HOperatorSet.GenEmptyObj(out ho_Rectangle);
      //   HOperatorSet.GenEmptyObj(out ho_ROIRT);
      //   HOperatorSet.GenEmptyObj(out ho_ContH);
      //   HOperatorSet.GenEmptyObj(out ho_ContV);
      //   HOperatorSet.GenEmptyObj(out ho_ContS);
      //   HOperatorSet.GenEmptyObj(out ho_CornerRT);
      //   HOperatorSet.GenEmptyObj(out ho_ROIRD);
      //   HOperatorSet.GenEmptyObj(out ho_CornerRD);
      //   HOperatorSet.GenEmptyObj(out ho_RegionInspect);
      //   HOperatorSet.GenEmptyObj(out ho_RegionDifference);
      //   HOperatorSet.GenEmptyObj(out ho_RegionOpening);
      //   HOperatorSet.GenEmptyObj(out ho_ChippingCandidate);
      //   HOperatorSet.GenEmptyObj(out ho_ChippingConnection);
      //   HOperatorSet.GenEmptyObj(out ho_ChippingResult);
      //   HOperatorSet.GenEmptyObj(out ho_RegionDifference1);
      //   HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
      //   HOperatorSet.GenEmptyObj(out ho_BaliCandidate);
      //   HOperatorSet.GenEmptyObj(out ho_BaliConnection);
      //   HOperatorSet.GenEmptyObj(out ho_BaliResult);
      //   HOperatorSet.GenEmptyObj(out ho_GoldenBoundary);
      //   HOperatorSet.GenEmptyObj(out ho_RegionLines);
      //   hv_Status = new HTuple();
      //   try
      //   {
      //      hv_Status.Dispose();
      //      hv_Status = 0;

      //      //找到panel的四個角點& golden panel
      //      //20220329 for條文狀背景
      //      //用亮threshold+convex動態製造golden panel, 藉以篩掉落在golden panel外的瑕疵(ex: 條文黑被當成chipping)




      //      hv_Width.Dispose(); hv_Height.Dispose();
      //      HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

      //      //找到失效區(目前是兩條線)，進行後續bypass
      //      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //      {
      //         ho_ImagePart.Dispose();
      //         HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart, 0, 0, 1000, hv_Width - 1);
      //      }
      //      ho_RegIgnore1.Dispose();
      //      GenIgnoreRegion(ho_ImagePart, out ho_RegIgnore1, hv_Height);
      //      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //      {
      //         ho_ImagePart2.Dispose();
      //         HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart2, hv_Height - 1001, 0,
      //             hv_Height - 1, hv_Width - 1);
      //      }
      //      ho_RegIgnore2.Dispose();
      //      GenIgnoreRegion(ho_ImagePart2, out ho_RegIgnore2, hv_Height);
      //      ho_RegIgnore.Dispose();
      //      HOperatorSet.Union2(ho_RegIgnore1, ho_RegIgnore2, out ho_RegIgnore);
      //      //* 取得 panel 的 Region 和 不含 PCB，純 panel 的 四角邊角座標
      //      //* (4個邊角定位不太準)(但只是做 ROI 用)
      //      ho_PanelBoundary.Dispose(); hv_Rows.Dispose(); hv_Cols.Dispose(); hv_Status.Dispose();
      //      GetCornerOfPanel(ho_Image, out ho_PanelBoundary, out hv_Rows, out hv_Cols,
      //          out hv_Status);
      //      ho_Cross.Dispose();
      //      HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Rows, hv_Cols, 600, 0.785398);
      //      if ((int) ( new HTuple(hv_Status.TupleNotEqual(0)) ) != 0)
      //      {
      //         ho_ImagePart.Dispose();
      //         ho_RegIgnore1.Dispose();
      //         ho_ImagePart2.Dispose();
      //         ho_RegIgnore2.Dispose();
      //         ho_RegIgnore.Dispose();
      //         ho_PanelBoundary.Dispose();
      //         ho_Cross.Dispose();
      //         ho_RegionClosing.Dispose();
      //         ho_Rectangle.Dispose();
      //         ho_ROIRT.Dispose();
      //         ho_ContH.Dispose();
      //         ho_ContV.Dispose();
      //         ho_ContS.Dispose();
      //         ho_CornerRT.Dispose();
      //         ho_ROIRD.Dispose();
      //         ho_CornerRD.Dispose();
      //         ho_RegionInspect.Dispose();
      //         ho_RegionDifference.Dispose();
      //         ho_RegionOpening.Dispose();
      //         ho_ChippingCandidate.Dispose();
      //         ho_ChippingConnection.Dispose();
      //         ho_ChippingResult.Dispose();
      //         ho_RegionDifference1.Dispose();
      //         ho_RegionOpening1.Dispose();
      //         ho_BaliCandidate.Dispose();
      //         ho_BaliConnection.Dispose();
      //         ho_BaliResult.Dispose();
      //         ho_GoldenBoundary.Dispose();
      //         ho_RegionLines.Dispose();

      //         hv_Width.Dispose();
      //         hv_Height.Dispose();
      //         hv_Rows.Dispose();
      //         hv_Cols.Dispose();
      //         hv_Row1.Dispose();
      //         hv_Col1.Dispose();
      //         hv_Row2.Dispose();
      //         hv_Col2.Dispose();
      //         hv_RectL.Dispose();
      //         hv_RowRT.Dispose();
      //         hv_ColRT.Dispose();
      //         hv_DistH.Dispose();
      //         hv_DistV.Dispose();
      //         hv_DistS.Dispose();
      //         hv_Area.Dispose();
      //         hv_StatusRT.Dispose();
      //         hv_RowRD.Dispose();
      //         hv_ColRD.Dispose();
      //         hv_StatusRD.Dispose();

      //         return;
      //      }

      //      //製造 Golden Sample
      //      //* 大closing填chipping
      //      ho_RegionClosing.Dispose();
      //      HOperatorSet.ClosingRectangle1(ho_PanelBoundary, out ho_RegionClosing, 50,
      //          50);
      //      //* 大opening消掉bali
      //      ho_GoldenPanel.Dispose();
      //      HOperatorSet.OpeningRectangle1(ho_RegionClosing, out ho_GoldenPanel, 50, 50);

      //      //找左側角點


      //      hv_Row1.Dispose(); hv_Col1.Dispose(); hv_Row2.Dispose(); hv_Col2.Dispose();
      //      HOperatorSet.SmallestRectangle1(ho_GoldenPanel, out hv_Row1, out hv_Col1, out hv_Row2,
      //          out hv_Col2);
      //      ho_Rectangle.Dispose();
      //      HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row1, hv_Col1, hv_Row2, hv_Col2);


      //      //用COF邊找細頂點，找不到的話直接用rect1的結果
      //      hv_RectL.Dispose();
      //      hv_RectL = 200;
      //      //右上 （在右上邊角產生一 rec1 ROI)
      //      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //      {
      //         ho_ROIRT.Dispose();
      //         HOperatorSet.GenRectangle1(out ho_ROIRT, ( hv_Rows.TupleSelect(0) ) - hv_RectL,
      //             ( hv_Cols.TupleSelect(0) ) - hv_RectL, ( hv_Rows.TupleSelect(0) ) + hv_RectL, ( hv_Cols.TupleSelect(
      //             0) ) + hv_RectL);
      //      }
      //      //* 輸出邊角的 水平邊/垂直邊/斜邊/導角Region
      //      ho_ContH.Dispose(); ho_ContV.Dispose(); ho_ContS.Dispose(); ho_CornerRT.Dispose(); hv_RowRT.Dispose(); hv_ColRT.Dispose(); hv_DistH.Dispose(); hv_DistV.Dispose(); hv_DistS.Dispose(); hv_Area.Dispose(); hv_StatusRT.Dispose();
      //      DetectCorner(ho_Image, ho_ROIRT, out ho_ContH, out ho_ContV, out ho_ContS,
      //          out ho_CornerRT, 0, out hv_RowRT, out hv_ColRT, out hv_DistH, out hv_DistV,
      //          out hv_DistS, out hv_Area, out hv_StatusRT);
      //      //右下 （在右下邊角產生一 rec1 ROI）
      //      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //      {
      //         ho_ROIRD.Dispose();
      //         HOperatorSet.GenRectangle1(out ho_ROIRD, ( hv_Rows.TupleSelect(3) ) - hv_RectL,
      //             ( hv_Cols.TupleSelect(3) ) - hv_RectL, ( hv_Rows.TupleSelect(3) ) + hv_RectL, ( hv_Cols.TupleSelect(
      //             3) ) + hv_RectL);
      //      }
      //      ho_ContH.Dispose(); ho_ContV.Dispose(); ho_ContS.Dispose(); ho_CornerRD.Dispose(); hv_RowRD.Dispose(); hv_ColRD.Dispose(); hv_DistH.Dispose(); hv_DistV.Dispose(); hv_DistS.Dispose(); hv_Area.Dispose(); hv_StatusRD.Dispose();
      //      DetectCorner(ho_Image, ho_ROIRD, out ho_ContH, out ho_ContV, out ho_ContS,
      //          out ho_CornerRD, 3, out hv_RowRD, out hv_ColRD, out hv_DistH, out hv_DistV,
      //          out hv_DistS, out hv_Area, out hv_StatusRD);

      //      //Rows,Cols 是粗捉4個邊角的座標
      //      if ((int) ( ( new HTuple(hv_StatusRT.TupleNotEqual(0)) ).TupleOr(new HTuple(hv_StatusRD.TupleNotEqual(
      //          0))) ) != 0)
      //      {
      //         hv_RowRT.Dispose();
      //         using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //         {
      //            hv_RowRT = hv_Rows.TupleSelect(
      //                0);
      //         }
      //         hv_ColRT.Dispose();
      //         using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //         {
      //            hv_ColRT = hv_Cols.TupleSelect(
      //                0);
      //         }
      //         hv_RowRD.Dispose();
      //         using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //         {
      //            hv_RowRD = hv_Rows.TupleSelect(
      //                3);
      //         }
      //         hv_ColRD.Dispose();
      //         using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //         {
      //            hv_ColRD = hv_Cols.TupleSelect(
      //                3);
      //         }
      //      }


      //      //* 取得右側角點連線的角度（法向量）
      //      //radAAA := atan(abs(ColRD-ColRT)/abs(RowRD-RowRT))
      //      //* 產生出可切割 PCB 板的直線，再來排除 PCB 區域
      //      //* Cols[1] 是 panel 左上角點 column 座標
      //      //* DistToRefLine 是像素距離
      //      //gen_region_hline (RegionLine, radAAA, Cols[1]+DistToRefLine)

      //      //全圖減掉Line Region，大面積的即為要檢區
      //      //difference (Image, RegionLine, RegionSplit)
      //      //connection (RegionSplit, ConnectedRegions)
      //      //select_shape_std (ConnectedRegions, RegionInspect, 'max_area', 70)

      //      //* 產生PCB板側的 檢測排除區域
      //      //difference (Image, RegionInspect, PcbRec1)
      //      //* reduce_domain (Image, PcbRec1, PcbRec1Reduced)
      //      //* threshold (PcbRec1Reduced, PcbNullRegion, 200, 255)
      //      //* opening_rectangle1 (PcbNullRegion, RegionOpening2, 32, 32)
      //      //* connection (RegionOpening2, ConnectedRegions1)
      //      //* select_shape (RegionOpening2, SelectedRegions, 'area', 'and', 100000, 9e9)
      //      //* union1 (SelectedRegions, RegionUnion)
      //      //* shape_trans (RegionUnion, RegionTrans, 'rectangle2')
      //      //* dilation_rectangle1 (RegionTrans, ExcludeRegion, 125, 11)

      //      //取得 chip 檢測區域
      //      ho_RegionInspect.Dispose();
      //      GenRegionInspect(ho_Image, ho_CornerRT, ho_CornerRD, out ho_RegionInspect,
      //          40, 40, 170, 255, 50);


      //      //檢Chipping
      //      ho_RegionDifference.Dispose();
      //      HOperatorSet.Difference(ho_GoldenPanel, ho_PanelBoundary, out ho_RegionDifference
      //          );
      //      ho_RegionOpening.Dispose();
      //      HOperatorSet.OpeningCircle(ho_RegionDifference, out ho_RegionOpening, 1);
      //      ho_ChippingCandidate.Dispose();
      //      HOperatorSet.Intersection(ho_RegionOpening, ho_RegionInspect, out ho_ChippingCandidate
      //          );
      //      ho_ChippingConnection.Dispose();
      //      HOperatorSet.Connection(ho_ChippingCandidate, out ho_ChippingConnection);
      //      ho_ChippingResult.Dispose();
      //      HOperatorSet.SelectShape(ho_ChippingConnection, out ho_ChippingResult, "area",
      //          "and", hv_AreaChipping, 9e9);
      //      //
      //      //* count_obj (ChippingCandidate2, ChippingCandidateNumber)
      //      //gen_empty_obj (ChippingResult)
      //      //* for I := 1 to ChippingCandidateNumber by 1
      //      //*     select_obj (ChippingCandidate2, ChippingSelected, I)
      //      //*     intersection (ChippingSelected, ExcludeRegion, RegionIntersection)
      //      //area_center (RegionIntersection, Area1, Row, Column)
      //      //if (Area1=0)
      //      //*         concat_obj (ChippingResult, ChippingSelected, ChippingResult)
      //      //endif
      //      //* endfor

      //      //檢Bali
      //      ho_RegionDifference1.Dispose();
      //      HOperatorSet.Difference(ho_PanelBoundary, ho_GoldenPanel, out ho_RegionDifference1
      //          );
      //      ho_RegionOpening1.Dispose();
      //      HOperatorSet.OpeningCircle(ho_RegionDifference1, out ho_RegionOpening1, 1);
      //      ho_BaliCandidate.Dispose();
      //      HOperatorSet.Intersection(ho_RegionOpening1, ho_RegionInspect, out ho_BaliCandidate
      //          );
      //      ho_BaliConnection.Dispose();
      //      HOperatorSet.Connection(ho_BaliCandidate, out ho_BaliConnection);
      //      ho_BaliResult.Dispose();
      //      HOperatorSet.SelectShape(ho_BaliConnection, out ho_BaliResult, "area", "and",
      //          hv_AreaBali, 9e9);

      //      //* count_obj (BaliCandidate2, BaliCandidateNumber)
      //      //gen_empty_obj (BaliResult)
      //      //* for I := 1 to BaliCandidateNumber by 1
      //      //*     select_obj (BaliCandidate2, BaliSelected, I)
      //      //*     intersection (BaliSelected, ExcludeRegion, RegionIntersection)
      //      //*     area_center (RegionIntersection, Area1, Row, Column)
      //      //*     if(Area1=0)
      //      //*         concat_obj (BaliResult, BaliSelected, BaliResult)
      //      //*     endif
      //      //* endfor

      //      //顯示Panel邊界
      //      ho_GoldenBoundary.Dispose();
      //      HOperatorSet.Boundary(ho_GoldenPanel, out ho_GoldenBoundary, "outer");
      //      ho_RegionLines.Dispose();
      //      HOperatorSet.Intersection(ho_GoldenBoundary, ho_RegionInspect, out ho_RegionLines
      //          );
      //      ho_Boundary.Dispose();
      //      HOperatorSet.GenContourRegionXld(ho_RegionLines, out ho_Boundary, "center");

      //      ho_RegionsResult.Dispose();
      //      HOperatorSet.Union2(ho_ChippingResult, ho_BaliResult, out ho_RegionsResult);
      //      ho_ImagePart.Dispose();
      //      ho_RegIgnore1.Dispose();
      //      ho_ImagePart2.Dispose();
      //      ho_RegIgnore2.Dispose();
      //      ho_RegIgnore.Dispose();
      //      ho_PanelBoundary.Dispose();
      //      ho_Cross.Dispose();
      //      ho_RegionClosing.Dispose();
      //      ho_Rectangle.Dispose();
      //      ho_ROIRT.Dispose();
      //      ho_ContH.Dispose();
      //      ho_ContV.Dispose();
      //      ho_ContS.Dispose();
      //      ho_CornerRT.Dispose();
      //      ho_ROIRD.Dispose();
      //      ho_CornerRD.Dispose();
      //      ho_RegionInspect.Dispose();
      //      ho_RegionDifference.Dispose();
      //      ho_RegionOpening.Dispose();
      //      ho_ChippingCandidate.Dispose();
      //      ho_ChippingConnection.Dispose();
      //      ho_ChippingResult.Dispose();
      //      ho_RegionDifference1.Dispose();
      //      ho_RegionOpening1.Dispose();
      //      ho_BaliCandidate.Dispose();
      //      ho_BaliConnection.Dispose();
      //      ho_BaliResult.Dispose();
      //      ho_GoldenBoundary.Dispose();
      //      ho_RegionLines.Dispose();

      //      hv_Width.Dispose();
      //      hv_Height.Dispose();
      //      hv_Rows.Dispose();
      //      hv_Cols.Dispose();
      //      hv_Row1.Dispose();
      //      hv_Col1.Dispose();
      //      hv_Row2.Dispose();
      //      hv_Col2.Dispose();
      //      hv_RectL.Dispose();
      //      hv_RowRT.Dispose();
      //      hv_ColRT.Dispose();
      //      hv_DistH.Dispose();
      //      hv_DistV.Dispose();
      //      hv_DistS.Dispose();
      //      hv_Area.Dispose();
      //      hv_StatusRT.Dispose();
      //      hv_RowRD.Dispose();
      //      hv_ColRD.Dispose();
      //      hv_StatusRD.Dispose();

      //      return;

      //   }
      //   catch (HalconException HDevExpDefaultException)
      //   {
      //      ho_ImagePart.Dispose();
      //      ho_RegIgnore1.Dispose();
      //      ho_ImagePart2.Dispose();
      //      ho_RegIgnore2.Dispose();
      //      ho_RegIgnore.Dispose();
      //      ho_PanelBoundary.Dispose();
      //      ho_Cross.Dispose();
      //      ho_RegionClosing.Dispose();
      //      ho_Rectangle.Dispose();
      //      ho_ROIRT.Dispose();
      //      ho_ContH.Dispose();
      //      ho_ContV.Dispose();
      //      ho_ContS.Dispose();
      //      ho_CornerRT.Dispose();
      //      ho_ROIRD.Dispose();
      //      ho_CornerRD.Dispose();
      //      ho_RegionInspect.Dispose();
      //      ho_RegionDifference.Dispose();
      //      ho_RegionOpening.Dispose();
      //      ho_ChippingCandidate.Dispose();
      //      ho_ChippingConnection.Dispose();
      //      ho_ChippingResult.Dispose();
      //      ho_RegionDifference1.Dispose();
      //      ho_RegionOpening1.Dispose();
      //      ho_BaliCandidate.Dispose();
      //      ho_BaliConnection.Dispose();
      //      ho_BaliResult.Dispose();
      //      ho_GoldenBoundary.Dispose();
      //      ho_RegionLines.Dispose();

      //      hv_Width.Dispose();
      //      hv_Height.Dispose();
      //      hv_Rows.Dispose();
      //      hv_Cols.Dispose();
      //      hv_Row1.Dispose();
      //      hv_Col1.Dispose();
      //      hv_Row2.Dispose();
      //      hv_Col2.Dispose();
      //      hv_RectL.Dispose();
      //      hv_RowRT.Dispose();
      //      hv_ColRT.Dispose();
      //      hv_DistH.Dispose();
      //      hv_DistV.Dispose();
      //      hv_DistS.Dispose();
      //      hv_Area.Dispose();
      //      hv_StatusRT.Dispose();
      //      hv_RowRD.Dispose();
      //      hv_ColRD.Dispose();
      //      hv_StatusRD.Dispose();

      //      throw HDevExpDefaultException;
      //   }
      //}

      public void FindIDSN(HObject ho_GoldenPanel, HObject ho_ImageSource, out HObject ho_SymbolBarcode,
            out HObject ho_SymbolQR, HTuple hv_BarCodeHandle, HTuple hv_DataCodeHandleQR,
            out HTuple hv_BarcodeStrings, out HTuple hv_QRStrings)
        {




            // Local iconic variables 

            HObject ho_ImageReduced, ho_ImagePart, ho_SymbolBarcodeOrigin;
            HObject ho_SymbolXLDsQR, ho_SymbolQROrigin;

            // Local control variables 

            HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
            HTuple hv_PanelWidth = new HTuple(), hv_PanelHeight = new HTuple();
            HTuple hv_RowOffset = new HTuple(), hv_ColOffset = new HTuple();
            HTuple hv_ResultHandles = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_SymbolBarcode);
            HOperatorSet.GenEmptyObj(out ho_SymbolQR);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_SymbolBarcodeOrigin);
            HOperatorSet.GenEmptyObj(out ho_SymbolXLDsQR);
            HOperatorSet.GenEmptyObj(out ho_SymbolQROrigin);
            hv_BarcodeStrings = new HTuple();
            hv_QRStrings = new HTuple();
            try
            {
                //找barcode
                hv_Row1.Dispose(); hv_Col1.Dispose(); hv_Row2.Dispose(); hv_Col2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_GoldenPanel, out hv_Row1, out hv_Col1, out hv_Row2,
                    out hv_Col2);
                hv_PanelWidth.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_PanelWidth = hv_Col2 - hv_Col1;
                }
                hv_PanelHeight.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_PanelHeight = hv_Row2 - hv_Row1;
                }
                hv_RowOffset.Dispose();
                hv_RowOffset = new HTuple(hv_Row1);
                //ColOffset := Col1+PanelWidth/3*2
                hv_ColOffset.Dispose();
                hv_ColOffset = new HTuple(hv_Col1);

                //gen_rectangle1 (Rectangle, RowOffset, ColOffset, RowOffset+PanelHeight/4-1, Col1+PanelWidth-1)

                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageSource, ho_GoldenPanel, out ho_ImageReduced
                    );
                ho_ImagePart.Dispose();
                HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart);

                ho_SymbolBarcodeOrigin.Dispose(); hv_BarcodeStrings.Dispose();
                HOperatorSet.FindBarCode(ho_ImagePart, out ho_SymbolBarcodeOrigin, hv_BarCodeHandle,
                    "Code 39", out hv_BarcodeStrings);
                ho_SymbolBarcode.Dispose();
                HOperatorSet.MoveRegion(ho_SymbolBarcodeOrigin, out ho_SymbolBarcode, hv_RowOffset,
                    hv_ColOffset);

                ho_SymbolXLDsQR.Dispose(); hv_ResultHandles.Dispose(); hv_QRStrings.Dispose();
                HOperatorSet.FindDataCode2d(ho_ImagePart, out ho_SymbolXLDsQR, hv_DataCodeHandleQR,
                    new HTuple(), new HTuple(), out hv_ResultHandles, out hv_QRStrings);
                ho_SymbolQROrigin.Dispose();
                HOperatorSet.GenRegionContourXld(ho_SymbolXLDsQR, out ho_SymbolQROrigin, "filled");
                ho_SymbolQR.Dispose();
                HOperatorSet.MoveRegion(ho_SymbolQROrigin, out ho_SymbolQR, hv_RowOffset, hv_ColOffset);
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_SymbolBarcodeOrigin.Dispose();
                ho_SymbolXLDsQR.Dispose();
                ho_SymbolQROrigin.Dispose();

                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();
                hv_PanelWidth.Dispose();
                hv_PanelHeight.Dispose();
                hv_RowOffset.Dispose();
                hv_ColOffset.Dispose();
                hv_ResultHandles.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_SymbolBarcodeOrigin.Dispose();
                ho_SymbolXLDsQR.Dispose();
                ho_SymbolQROrigin.Dispose();

                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();
                hv_PanelWidth.Dispose();
                hv_PanelHeight.Dispose();
                hv_RowOffset.Dispose();
                hv_ColOffset.Dispose();
                hv_ResultHandles.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void GenIgnoreRegion(HObject ho_ImagePart, out HObject ho_RegIgnore, HTuple hv_Height)
        {




            // Local iconic variables 

            HObject ho_Region, ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_Rectangle;

            // Local control variables 

            HTuple hv_Area = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_ignoreW = new HTuple();
            HTuple hv_ignore0 = new HTuple(), hv_ignoreH = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_RegIgnore);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            try
            {
                ho_Region.Dispose();
                HOperatorSet.VarThreshold(ho_ImagePart, out ho_Region, 1500, 15, 0.2, 80, "light");
                //threshold (ImagePart, Region, 150, 255)
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                //篩屏蔽區
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "height",
                    "and", 900, 99999);
                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenter(ho_SelectedRegions, out hv_Area, out hv_Row, out hv_Column);
                hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_SelectedRegions, out hv_Row1, out hv_Column1,
                    out hv_Row2, out hv_Column2);

                //建立屏蔽區
                hv_ignoreW.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ignoreW = (hv_Column2 - hv_Column1) * 2;
                }
                hv_ignore0.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ignore0 = HTuple.TupleGenConst(
                        new HTuple(hv_ignoreW.TupleLength()), 0);
                }
                hv_ignoreH.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ignoreH = HTuple.TupleGenConst(
                        new HTuple(hv_ignoreW.TupleLength()), hv_Height);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Rectangle.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle, hv_ignore0, hv_Column - (hv_ignoreW / 2),
                        hv_ignoreH - 1, hv_Column + (hv_ignoreW / 2));
                }
                ho_RegIgnore.Dispose();
                HOperatorSet.Union1(ho_Rectangle, out ho_RegIgnore);
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Rectangle.Dispose();

                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_ignoreW.Dispose();
                hv_ignore0.Dispose();
                hv_ignoreH.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Rectangle.Dispose();

                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_ignoreW.Dispose();
                hv_ignore0.Dispose();
                hv_ignoreH.Dispose();

                throw HDevExpDefaultException;
            }
        }
      public void GenNGImage(HObject ho_ImageSource, HObject ho_Lines, HObject ho_ResultRegions,
      HObject ho_CornerXldAll, out HObject ho_ImageDefect, HTuple hv_pixelSize, HTuple hv_CorArea,
      HTuple hv_CorRows, HTuple hv_CorCols, HTuple hv_RegArea, HTuple hv_RegRows,
      HTuple hv_RegCols)
      {




         // Local iconic variables 

         HObject ho_Regions, ho_RegionBorder = null, ho_ImageLineR;
         HObject ho_ImageLineG, ho_ImageLineB, ho_ImageDefectR, ho_ImageDefectG;
         HObject ho_ImageDefectB, ho_ImageDefectRG;

         // Local control variables 

         HTuple hv_Number = new HTuple(), hv_CrossArea = new HTuple();
         HTuple hv_CrossRow = new HTuple(), hv_CrossColumn = new HTuple();
         HTuple hv_I = new HTuple(), hv_Width = new HTuple(), hv_Height = new HTuple();
         HTuple hv__hwinbuf = new HTuple(), hv_Font = new HTuple();
         HTuple hv_unitTran = new HTuple(), hv_J = new HTuple();
         HTuple hv_K = new HTuple();
         // Initialize local and output iconic variables 
         HOperatorSet.GenEmptyObj(out ho_ImageDefect);
         HOperatorSet.GenEmptyObj(out ho_Regions);
         HOperatorSet.GenEmptyObj(out ho_RegionBorder);
         HOperatorSet.GenEmptyObj(out ho_ImageLineR);
         HOperatorSet.GenEmptyObj(out ho_ImageLineG);
         HOperatorSet.GenEmptyObj(out ho_ImageLineB);
         HOperatorSet.GenEmptyObj(out ho_ImageDefectR);
         HOperatorSet.GenEmptyObj(out ho_ImageDefectG);
         HOperatorSet.GenEmptyObj(out ho_ImageDefectB);
         HOperatorSet.GenEmptyObj(out ho_ImageDefectRG);
         try
         {
            ho_Regions.Dispose();
            HOperatorSet.GenRegionContourXld(ho_Lines, out ho_Regions, "filled");
            hv_Number.Dispose();
            HOperatorSet.CountObj(ho_ResultRegions, out hv_Number);
            if ((int) ( new HTuple(hv_Number.TupleEqual(0)) ) != 0)
            {
               ho_RegionBorder.Dispose();
               HOperatorSet.GenEmptyRegion(out ho_RegionBorder);
            }
            else
            {
               ho_RegionBorder.Dispose();
               HOperatorSet.Boundary(ho_ResultRegions, out ho_RegionBorder, "inner");
               hv_CrossArea.Dispose(); hv_CrossRow.Dispose(); hv_CrossColumn.Dispose();
               HOperatorSet.AreaCenter(ho_ResultRegions, out hv_CrossArea, out hv_CrossRow,
                   out hv_CrossColumn);
            }

            ho_ImageLineR.Dispose();
            HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineR, 0,
                "fill");
            ho_ImageLineG.Dispose();
            HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineG, 255,
                "fill");
            ho_ImageLineB.Dispose();
            HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineB, 0,
                "fill");

            ho_ImageDefectR.Dispose();
            HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineR, out ho_ImageDefectR,
                255, "fill");
            ho_ImageDefectG.Dispose();
            HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineG, out ho_ImageDefectG,
                0, "fill");
            ho_ImageDefectB.Dispose();
            HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineB, out ho_ImageDefectB,
                0, "fill");

            //gen_empty_region (ConcatDefectCross)
            //if (Number>0)

            //gen_cross_contour_xld (DefectCross, CrossRow, CrossColumn, 600, rad(45))
            //* count_obj (DefectCross, CrossNumber)
            //* for I := 1 to CrossNumber by 1
            //*     select_obj (DefectCross, CrossSelected, I)
            //*     get_contour_xld (CrossSelected, CrossRow, CrossCol)
            //*     gen_region_polygon (CrossRegion, CrossRow, CrossCol)
            //*     dilation_rectangle1 (CrossRegion, CrossDilation, 2, 2)
            //*     concat_obj (ConcatDefectCross, CrossDilation, ConcatDefectCross)
            //* endfor


            //endif
            //* union1 (ConcatDefectCross, ConcatDefectCrossUnion)
            //* paint_region (ConcatDefectCrossUnion, ImageDefectR, ImageDefectCrossR, 255, 'fill')
            //* paint_region (ConcatDefectCrossUnion, ImageDefectG, ImageDefectCrossG, 0, 'fill')
            //* paint_region (ConcatDefectCrossUnion, ImageDefectB, ImageDefectCrossB, 0, 'fill')


            //* append_channel (ImageDefectCrossR, ImageDefectCrossG, ImageDefectCrossRG)
            //* append_channel (ImageDefectCrossRG, ImageDefectCrossB, ImageDefect)

            ho_ImageDefectRG.Dispose();
            HOperatorSet.AppendChannel(ho_ImageDefectR, ho_ImageDefectG, out ho_ImageDefectRG
                );
            ho_ImageDefect.Dispose();
            HOperatorSet.AppendChannel(ho_ImageDefectRG, ho_ImageDefectB, out ho_ImageDefect
                );

            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_ImageDefect, out hv_Width, out hv_Height);
            //注意：在 c# 中 dev_open_window 的 Mode 需改為 "buffer"
            HOperatorSet.SetWindowAttr("background_color", "black");
            HOperatorSet.OpenWindow(0, 0, hv_Width, hv_Height, 0, "buffer", "", out hv__hwinbuf);
            HDevWindowStack.Push(hv__hwinbuf);
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.DispObj(ho_ImageDefect, HDevWindowStack.GetActive());
            }
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.SetColor(HDevWindowStack.GetActive(), "orange");
            }
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.DispObj(ho_CornerXldAll, HDevWindowStack.GetActive());
            }
            //寫訊息
            hv_Font.Dispose();
            HOperatorSet.QueryFont(hv__hwinbuf, out hv_Font);
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               HOperatorSet.SetFont(hv__hwinbuf, ( hv_Font.TupleSelect(0) ) + "-20");
            }

            if ((int) ( new HTuple(hv_pixelSize.TupleEqual(-1)) ) != 0)
            {
               hv_unitTran.Dispose();
               hv_unitTran = 1;
            }
            else
            {
               hv_unitTran.Dispose();
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  hv_unitTran = hv_pixelSize / 1000.0;
               }
            }

            //* corner Area
            for (hv_I = 0; (int) hv_I <= (int) ( ( new HTuple(hv_CorArea.TupleLength()) ) - 1 ); hv_I = (int) hv_I + 1)
            {
               if (HDevWindowStack.IsOpen())
               {
                  using (HDevDisposeHelper dh = new HDevDisposeHelper())
                  {
                     HOperatorSet.DispText(HDevWindowStack.GetActive(), ( ( ( ( hv_CorArea.TupleSelect(
                         hv_I) ) * hv_unitTran ) ).TupleString(".2f") ) + " mm^2", "image", hv_CorRows.TupleSelect(
                         hv_I), hv_CorCols.TupleSelect(hv_I), "blue", "box", 0);
                  }
               }
            }

            //* chip & bali Area
            for (hv_J = 0; (int) hv_J <= (int) ( ( new HTuple(hv_RegArea.TupleLength()) ) - 1 ); hv_J = (int) hv_J + 1)
            {
               if (HDevWindowStack.IsOpen())
               {
                  using (HDevDisposeHelper dh = new HDevDisposeHelper())
                  {
                     HOperatorSet.DispText(HDevWindowStack.GetActive(), ( ( ( ( hv_RegArea.TupleSelect(
                         hv_J) ) * hv_unitTran ) ).TupleString(".2f") ) + " mm^2", "image", hv_RegRows.TupleSelect(
                         hv_J), hv_RegCols.TupleSelect(hv_J), "blue", "box", 0);
                  }
               }
            }

            //* NG circle
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
            }
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.SetDraw(HDevWindowStack.GetActive(), "margin");
            }
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 5);
            }
            for (hv_K = 0; (int) hv_K <= (int) ( ( new HTuple(hv_CrossRow.TupleLength()) ) - 1 ); hv_K = (int) hv_K + 1)
            {
               using (HDevDisposeHelper dh = new HDevDisposeHelper())
               {
                  HOperatorSet.DispCircle(hv__hwinbuf, hv_CrossRow.TupleSelect(hv_K), hv_CrossColumn.TupleSelect(
                      hv_K), 300);
               }
            }

            ho_ImageDefect.Dispose();
            HOperatorSet.DumpWindowImage(out ho_ImageDefect, hv__hwinbuf);
            if (HDevWindowStack.IsOpen())
            {
               HOperatorSet.CloseWindow(HDevWindowStack.Pop());
            }
            ho_Regions.Dispose();
            ho_RegionBorder.Dispose();
            ho_ImageLineR.Dispose();
            ho_ImageLineG.Dispose();
            ho_ImageLineB.Dispose();
            ho_ImageDefectR.Dispose();
            ho_ImageDefectG.Dispose();
            ho_ImageDefectB.Dispose();
            ho_ImageDefectRG.Dispose();

            hv_Number.Dispose();
            hv_CrossArea.Dispose();
            hv_CrossRow.Dispose();
            hv_CrossColumn.Dispose();
            hv_I.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
            hv__hwinbuf.Dispose();
            hv_Font.Dispose();
            hv_unitTran.Dispose();
            hv_J.Dispose();
            hv_K.Dispose();

            return;
         }
         catch (HalconException HDevExpDefaultException)
         {
            ho_Regions.Dispose();
            ho_RegionBorder.Dispose();
            ho_ImageLineR.Dispose();
            ho_ImageLineG.Dispose();
            ho_ImageLineB.Dispose();
            ho_ImageDefectR.Dispose();
            ho_ImageDefectG.Dispose();
            ho_ImageDefectB.Dispose();
            ho_ImageDefectRG.Dispose();

            hv_Number.Dispose();
            hv_CrossArea.Dispose();
            hv_CrossRow.Dispose();
            hv_CrossColumn.Dispose();
            hv_I.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
            hv__hwinbuf.Dispose();
            hv_Font.Dispose();
            hv_unitTran.Dispose();
            hv_J.Dispose();
            hv_K.Dispose();

            throw HDevExpDefaultException;
         }
      }
      //public void GenNGImage(HObject ho_ImageSource, HObject ho_Lines, HObject ho_ResultRegions,
      //out HObject ho_ImageDefect)
      //{



      //   // Stack for temporary objects 
      //   HObject[] OTemp = new HObject[20];

      //   // Local iconic variables 

      //   HObject ho_Regions, ho_RegionBorder = null, ho_ImageLineR;
      //   HObject ho_ImageLineG, ho_ImageLineB, ho_ImageDefectR, ho_ImageDefectG;
      //   HObject ho_ImageDefectB, ho_DefectCross, ho_ConcatDefectCross;
      //   HObject ho_CrossSelected = null, ho_CrossRegion = null, ho_CrossDilation = null;
      //   HObject ho_ConcatDefectCrossUnion, ho_ImageDefectCrossR;
      //   HObject ho_ImageDefectCrossG, ho_ImageDefectCrossB, ho_ImageDefectCrossRG;

      //   // Local control variables 

      //   HTuple hv_Number = new HTuple(), hv_CrossArea = new HTuple();
      //   HTuple hv_CrossRow = new HTuple(), hv_CrossColumn = new HTuple();
      //   HTuple hv_CrossNumber = new HTuple(), hv_I = new HTuple();
      //   HTuple hv_CrossCol = new HTuple();
      //   // Initialize local and output iconic variables 
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefect);
      //   HOperatorSet.GenEmptyObj(out ho_Regions);
      //   HOperatorSet.GenEmptyObj(out ho_RegionBorder);
      //   HOperatorSet.GenEmptyObj(out ho_ImageLineR);
      //   HOperatorSet.GenEmptyObj(out ho_ImageLineG);
      //   HOperatorSet.GenEmptyObj(out ho_ImageLineB);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectR);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectG);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectB);
      //   HOperatorSet.GenEmptyObj(out ho_DefectCross);
      //   HOperatorSet.GenEmptyObj(out ho_ConcatDefectCross);
      //   HOperatorSet.GenEmptyObj(out ho_CrossSelected);
      //   HOperatorSet.GenEmptyObj(out ho_CrossRegion);
      //   HOperatorSet.GenEmptyObj(out ho_CrossDilation);
      //   HOperatorSet.GenEmptyObj(out ho_ConcatDefectCrossUnion);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectCrossR);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectCrossG);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectCrossB);
      //   HOperatorSet.GenEmptyObj(out ho_ImageDefectCrossRG);
      //   try
      //   {
      //      ho_Regions.Dispose();
      //      HOperatorSet.GenRegionContourXld(ho_Lines, out ho_Regions, "filled");
      //      hv_Number.Dispose();
      //      HOperatorSet.CountObj(ho_ResultRegions, out hv_Number);
      //      if ((int) ( new HTuple(hv_Number.TupleEqual(0)) ) != 0)
      //      {
      //         ho_RegionBorder.Dispose();
      //         HOperatorSet.GenEmptyRegion(out ho_RegionBorder);
      //      }
      //      else
      //      {
      //         ho_RegionBorder.Dispose();
      //         HOperatorSet.Boundary(ho_ResultRegions, out ho_RegionBorder, "inner");
      //         hv_CrossArea.Dispose(); hv_CrossRow.Dispose(); hv_CrossColumn.Dispose();
      //         HOperatorSet.AreaCenter(ho_ResultRegions, out hv_CrossArea, out hv_CrossRow,
      //             out hv_CrossColumn);
      //      }

      //      ho_ImageLineR.Dispose();
      //      HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineR, 0,
      //          "fill");
      //      ho_ImageLineG.Dispose();
      //      HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineG, 255,
      //          "fill");
      //      ho_ImageLineB.Dispose();
      //      HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineB, 0,
      //          "fill");

      //      ho_ImageDefectR.Dispose();
      //      HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineR, out ho_ImageDefectR,
      //          255, "fill");
      //      ho_ImageDefectG.Dispose();
      //      HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineG, out ho_ImageDefectG,
      //          0, "fill");
      //      ho_ImageDefectB.Dispose();
      //      HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineB, out ho_ImageDefectB,
      //          0, "fill");


      //      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //      {
      //         ho_DefectCross.Dispose();
      //         HOperatorSet.GenCrossContourXld(out ho_DefectCross, hv_CrossRow, hv_CrossColumn,
      //             600, ( new HTuple(45) ).TupleRad());
      //      }
      //      hv_CrossNumber.Dispose();
      //      HOperatorSet.CountObj(ho_DefectCross, out hv_CrossNumber);
      //      ho_ConcatDefectCross.Dispose();
      //      HOperatorSet.GenEmptyObj(out ho_ConcatDefectCross);
      //      HTuple end_val21 = hv_CrossNumber;
      //      HTuple step_val21 = 1;
      //      for (hv_I = 1; hv_I.Continue(end_val21, step_val21); hv_I = hv_I.TupleAdd(step_val21))
      //      {
      //         ho_CrossSelected.Dispose();
      //         HOperatorSet.SelectObj(ho_DefectCross, out ho_CrossSelected, hv_I);
      //         hv_CrossRow.Dispose(); hv_CrossCol.Dispose();
      //         HOperatorSet.GetContourXld(ho_CrossSelected, out hv_CrossRow, out hv_CrossCol);
      //         ho_CrossRegion.Dispose();
      //         HOperatorSet.GenRegionPolygon(out ho_CrossRegion, hv_CrossRow, hv_CrossCol);
      //         ho_CrossDilation.Dispose();
      //         HOperatorSet.DilationRectangle1(ho_CrossRegion, out ho_CrossDilation, 3,
      //             3);
      //         {
      //            HObject ExpTmpOutVar_0;
      //            HOperatorSet.ConcatObj(ho_ConcatDefectCross, ho_CrossDilation, out ExpTmpOutVar_0
      //                );
      //            ho_ConcatDefectCross.Dispose();
      //            ho_ConcatDefectCross = ExpTmpOutVar_0;
      //         }
      //      }
      //      ho_ConcatDefectCrossUnion.Dispose();
      //      HOperatorSet.Union1(ho_ConcatDefectCross, out ho_ConcatDefectCrossUnion);
      //      ho_ImageDefectCrossR.Dispose();
      //      HOperatorSet.PaintRegion(ho_ConcatDefectCrossUnion, ho_ImageDefectR, out ho_ImageDefectCrossR,
      //          255, "fill");
      //      ho_ImageDefectCrossG.Dispose();
      //      HOperatorSet.PaintRegion(ho_ConcatDefectCrossUnion, ho_ImageDefectG, out ho_ImageDefectCrossG,
      //          0, "fill");
      //      ho_ImageDefectCrossB.Dispose();
      //      HOperatorSet.PaintRegion(ho_ConcatDefectCrossUnion, ho_ImageDefectB, out ho_ImageDefectCrossB,
      //          0, "fill");


      //      //boundary (ErrCorner, RegionErrBorder, 'inner')
      //      //paint_region (RegionErrBorder, ImageDefectR, ImageFinalR, 255, 'fill')
      //      //paint_region (RegionErrBorder, ImageDefectG, ImageFinalG, 0, 'fill')
      //      //paint_region (RegionErrBorder, ImageDefectB, ImageFinalB, 0, 'fill')
      //      //paint_region (Regions, ImageSource, ImagePaintG, 255, 'fill')
      //      //append_channel (ImageDefectR, ImageDefectG, ImageDefectRG)
      //      //append_channel (ImageDefectRG, ImageDefectB, ImageDefect)

      //      ho_ImageDefectCrossRG.Dispose();
      //      HOperatorSet.AppendChannel(ho_ImageDefectCrossR, ho_ImageDefectCrossG, out ho_ImageDefectCrossRG
      //          );
      //      ho_ImageDefect.Dispose();
      //      HOperatorSet.AppendChannel(ho_ImageDefectCrossRG, ho_ImageDefectCrossB, out ho_ImageDefect
      //          );

      //      ho_Regions.Dispose();
      //      ho_RegionBorder.Dispose();
      //      ho_ImageLineR.Dispose();
      //      ho_ImageLineG.Dispose();
      //      ho_ImageLineB.Dispose();
      //      ho_ImageDefectR.Dispose();
      //      ho_ImageDefectG.Dispose();
      //      ho_ImageDefectB.Dispose();
      //      ho_DefectCross.Dispose();
      //      ho_ConcatDefectCross.Dispose();
      //      ho_CrossSelected.Dispose();
      //      ho_CrossRegion.Dispose();
      //      ho_CrossDilation.Dispose();
      //      ho_ConcatDefectCrossUnion.Dispose();
      //      ho_ImageDefectCrossR.Dispose();
      //      ho_ImageDefectCrossG.Dispose();
      //      ho_ImageDefectCrossB.Dispose();
      //      ho_ImageDefectCrossRG.Dispose();

      //      hv_Number.Dispose();
      //      hv_CrossArea.Dispose();
      //      hv_CrossRow.Dispose();
      //      hv_CrossColumn.Dispose();
      //      hv_CrossNumber.Dispose();
      //      hv_I.Dispose();
      //      hv_CrossCol.Dispose();

      //      return;
      //   }
      //   catch (HalconException HDevExpDefaultException)
      //   {
      //      ho_Regions.Dispose();
      //      ho_RegionBorder.Dispose();
      //      ho_ImageLineR.Dispose();
      //      ho_ImageLineG.Dispose();
      //      ho_ImageLineB.Dispose();
      //      ho_ImageDefectR.Dispose();
      //      ho_ImageDefectG.Dispose();
      //      ho_ImageDefectB.Dispose();
      //      ho_DefectCross.Dispose();
      //      ho_ConcatDefectCross.Dispose();
      //      ho_CrossSelected.Dispose();
      //      ho_CrossRegion.Dispose();
      //      ho_CrossDilation.Dispose();
      //      ho_ConcatDefectCrossUnion.Dispose();
      //      ho_ImageDefectCrossR.Dispose();
      //      ho_ImageDefectCrossG.Dispose();
      //      ho_ImageDefectCrossB.Dispose();
      //      ho_ImageDefectCrossRG.Dispose();

      //      hv_Number.Dispose();
      //      hv_CrossArea.Dispose();
      //      hv_CrossRow.Dispose();
      //      hv_CrossColumn.Dispose();
      //      hv_CrossNumber.Dispose();
      //      hv_I.Dispose();
      //      hv_CrossCol.Dispose();

      //      throw HDevExpDefaultException;
      //   }
      //}

      //public void GetCornerOfPanel(HObject ho_Image, out HObject ho_PanelBoundary, out HTuple hv_Row,
      //      out HTuple hv_Col, out HTuple hv_Status)
      //  {



      //      // Local iconic variables 

      //      HObject ho_Region, ho_RegionFillUp, ho_RegionOpening;
      //      HObject ho_ConnectedRegions, ho_RegionSensor;

      //      // Local control variables 

      //      HTuple hv_AbsoluteHisto = new HTuple(), hv_RelativeHisto = new HTuple();
      //      HTuple hv_MinThresh = new HTuple(), hv_MaxThresh = new HTuple();
      //      HTuple hv_Row1 = new HTuple(), hv_Column = new HTuple();
      //      HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
      //      HTuple hv_Length2 = new HTuple(), hv_P1 = new HTuple();
      //      HTuple hv_P2 = new HTuple(), hv_P3 = new HTuple(), hv_P4 = new HTuple();
      //      // Initialize local and output iconic variables 
      //      HOperatorSet.GenEmptyObj(out ho_PanelBoundary);
      //      HOperatorSet.GenEmptyObj(out ho_Region);
      //      HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
      //      HOperatorSet.GenEmptyObj(out ho_RegionOpening);
      //      HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
      //      HOperatorSet.GenEmptyObj(out ho_RegionSensor);
      //      hv_Row = new HTuple();
      //      hv_Col = new HTuple();
      //      hv_Status = new HTuple();
      //      try
      //      {
      //          hv_Status.Dispose();
      //          hv_Status = 0;
      //          hv_AbsoluteHisto.Dispose(); hv_RelativeHisto.Dispose();
      //          HOperatorSet.GrayHisto(ho_Image, ho_Image, out hv_AbsoluteHisto, out hv_RelativeHisto);
      //          hv_MinThresh.Dispose(); hv_MaxThresh.Dispose();
      //          HOperatorSet.HistoToThresh(hv_AbsoluteHisto, 30, out hv_MinThresh, out hv_MaxThresh);
      //          if ((int)(new HTuple((new HTuple(hv_MinThresh.TupleLength())).TupleLess(2))) != 0)
      //          {
      //              hv_Status.Dispose();
      //              hv_Status = -1;
      //              ho_Region.Dispose();
      //              ho_RegionFillUp.Dispose();
      //              ho_RegionOpening.Dispose();
      //              ho_ConnectedRegions.Dispose();
      //              ho_RegionSensor.Dispose();

      //              hv_AbsoluteHisto.Dispose();
      //              hv_RelativeHisto.Dispose();
      //              hv_MinThresh.Dispose();
      //              hv_MaxThresh.Dispose();
      //              hv_Row1.Dispose();
      //              hv_Column.Dispose();
      //              hv_Phi.Dispose();
      //              hv_Length1.Dispose();
      //              hv_Length2.Dispose();
      //              hv_P1.Dispose();
      //              hv_P2.Dispose();
      //              hv_P3.Dispose();
      //              hv_P4.Dispose();

      //              return;
      //          }
      //          using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //          {
      //              ho_Region.Dispose();
      //              HOperatorSet.Threshold(ho_Image, out ho_Region, hv_MaxThresh.TupleSelect((new HTuple(hv_MaxThresh.TupleLength()
      //                  )) - 2), hv_MaxThresh.TupleSelect((new HTuple(hv_MaxThresh.TupleLength())) - 1));
      //          }

      //          ho_RegionFillUp.Dispose();
      //          HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
      //          //把面積<洞的補起來

      //          //fill_up_shape (Region, RegionTmp, 'convexity', 0, 0.98)
      //          //fill_up_shape (RegionTmp, RegionFillUp, 'area', 0, 100000)

      //          //消除上下兩條線
      //          ho_RegionOpening.Dispose();
      //          HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening, 200,
      //              1);
      //          ho_ConnectedRegions.Dispose();
      //          HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
      //          ho_PanelBoundary.Dispose();
      //          HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_PanelBoundary, "max_area",
      //              70);
      //          //找到Panel長邊的長，做opening濾掉cof邊
      //          //smallest_rectangle1 (RegionMax, Row1, Column1, Row2, Column2)
      //          //opening_rectangle1 (RegionMax, PanelBoundary, 1, (Row2-Row1)*0.9)
      //          //shape_trans (RegionMax, PanelBoundary, 'convex')

      //          //找到Panel長邊的長，做opening濾掉cof邊剩Sensor區
      //          hv_Row1.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
      //          HOperatorSet.SmallestRectangle2(ho_PanelBoundary, out hv_Row1, out hv_Column,
      //              out hv_Phi, out hv_Length1, out hv_Length2);
      //          using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //          {
      //              ho_RegionSensor.Dispose();
      //              HOperatorSet.OpeningRectangle1(ho_PanelBoundary, out ho_RegionSensor, 1, (hv_Length1 * 2) * 0.95);
      //          }
      //          //Fit Sensor區成四邊形，找到四個角點
      //          hv_P1.Dispose(); hv_P2.Dispose(); hv_P3.Dispose(); hv_P4.Dispose();
      //          RE1P(ho_RegionSensor, out hv_P1, out hv_P2, out hv_P3, out hv_P4);
      //          //RE2P (RegionSensor, P1, P2, P3, P4)
      //          hv_Row.Dispose();
      //          using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //          {
      //              hv_Row = new HTuple();
      //              hv_Row = hv_Row.TupleConcat(hv_P1.TupleSelect(
      //                  0));
      //              hv_Row = hv_Row.TupleConcat(hv_P2.TupleSelect(0));
      //              hv_Row = hv_Row.TupleConcat(hv_P3.TupleSelect(
      //                  0));
      //              hv_Row = hv_Row.TupleConcat(hv_P4.TupleSelect(0));
      //          }
      //          hv_Col.Dispose();
      //          using (HDevDisposeHelper dh = new HDevDisposeHelper())
      //          {
      //              hv_Col = new HTuple();
      //              hv_Col = hv_Col.TupleConcat(hv_P1.TupleSelect(
      //                  1));
      //              hv_Col = hv_Col.TupleConcat(hv_P2.TupleSelect(1));
      //              hv_Col = hv_Col.TupleConcat(hv_P3.TupleSelect(
      //                  1));
      //              hv_Col = hv_Col.TupleConcat(hv_P4.TupleSelect(1));
      //          }

      //          ho_Region.Dispose();
      //          ho_RegionFillUp.Dispose();
      //          ho_RegionOpening.Dispose();
      //          ho_ConnectedRegions.Dispose();
      //          ho_RegionSensor.Dispose();

      //          hv_AbsoluteHisto.Dispose();
      //          hv_RelativeHisto.Dispose();
      //          hv_MinThresh.Dispose();
      //          hv_MaxThresh.Dispose();
      //          hv_Row1.Dispose();
      //          hv_Column.Dispose();
      //          hv_Phi.Dispose();
      //          hv_Length1.Dispose();
      //          hv_Length2.Dispose();
      //          hv_P1.Dispose();
      //          hv_P2.Dispose();
      //          hv_P3.Dispose();
      //          hv_P4.Dispose();

      //          return;
      //      }
      //      catch (HalconException HDevExpDefaultException)
      //      {
      //          ho_Region.Dispose();
      //          ho_RegionFillUp.Dispose();
      //          ho_RegionOpening.Dispose();
      //          ho_ConnectedRegions.Dispose();
      //          ho_RegionSensor.Dispose();

      //          hv_AbsoluteHisto.Dispose();
      //          hv_RelativeHisto.Dispose();
      //          hv_MinThresh.Dispose();
      //          hv_MaxThresh.Dispose();
      //          hv_Row1.Dispose();
      //          hv_Column.Dispose();
      //          hv_Phi.Dispose();
      //          hv_Length1.Dispose();
      //          hv_Length2.Dispose();
      //          hv_P1.Dispose();
      //          hv_P2.Dispose();
      //          hv_P3.Dispose();
      //          hv_P4.Dispose();

      //          throw HDevExpDefaultException;
      //      }
      //  }
      public void GetCornerOfPanel(HObject ho_Image, out HObject ho_PanelBoundary, out HTuple hv_Row,
      out HTuple hv_Col, out HTuple hv_Status)
      {



         // Local iconic variables 

         HObject ho_Region, ho_RegionFillUp, ho_RegionOpening;
         HObject ho_ConnectedRegions, ho_RegionOpening1, ho_RegionSensor;
         HObject ho_Cross;

         // Local control variables 

         HTuple hv_AbsoluteHisto = new HTuple(), hv_RelativeHisto = new HTuple();
         HTuple hv_MinThresh = new HTuple(), hv_MaxThresh = new HTuple();
         HTuple hv_Row1 = new HTuple(), hv_Column = new HTuple();
         HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
         HTuple hv_Length2 = new HTuple(), hv_P1 = new HTuple();
         HTuple hv_P2 = new HTuple(), hv_P3 = new HTuple(), hv_P4 = new HTuple();
         // Initialize local and output iconic variables 
         HOperatorSet.GenEmptyObj(out ho_PanelBoundary);
         HOperatorSet.GenEmptyObj(out ho_Region);
         HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
         HOperatorSet.GenEmptyObj(out ho_RegionOpening);
         HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
         HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
         HOperatorSet.GenEmptyObj(out ho_RegionSensor);
         HOperatorSet.GenEmptyObj(out ho_Cross);
         hv_Row = new HTuple();
         hv_Col = new HTuple();
         hv_Status = new HTuple();
         try
         {
            hv_Status.Dispose();
            hv_Status = 0;
            hv_AbsoluteHisto.Dispose(); hv_RelativeHisto.Dispose();
            HOperatorSet.GrayHisto(ho_Image, ho_Image, out hv_AbsoluteHisto, out hv_RelativeHisto);
            hv_MinThresh.Dispose(); hv_MaxThresh.Dispose();
            HOperatorSet.HistoToThresh(hv_AbsoluteHisto, 30, out hv_MinThresh, out hv_MaxThresh);
            if ((int) ( new HTuple(( new HTuple(hv_MinThresh.TupleLength()) ).TupleLess(2)) ) != 0)
            {
               hv_Status.Dispose();
               hv_Status = -1;
               ho_Region.Dispose();
               ho_RegionFillUp.Dispose();
               ho_RegionOpening.Dispose();
               ho_ConnectedRegions.Dispose();
               ho_RegionOpening1.Dispose();
               ho_RegionSensor.Dispose();
               ho_Cross.Dispose();

               hv_AbsoluteHisto.Dispose();
               hv_RelativeHisto.Dispose();
               hv_MinThresh.Dispose();
               hv_MaxThresh.Dispose();
               hv_Row1.Dispose();
               hv_Column.Dispose();
               hv_Phi.Dispose();
               hv_Length1.Dispose();
               hv_Length2.Dispose();
               hv_P1.Dispose();
               hv_P2.Dispose();
               hv_P3.Dispose();
               hv_P4.Dispose();

               return;
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_Region.Dispose();
               HOperatorSet.Threshold(ho_Image, out ho_Region, hv_MaxThresh.TupleSelect(( new HTuple(hv_MaxThresh.TupleLength()
                   ) ) - 2), hv_MaxThresh.TupleSelect(( new HTuple(hv_MaxThresh.TupleLength()) ) - 1));
            }

            ho_RegionFillUp.Dispose();
            HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
            //把面積<洞的補起來

            //fill_up_shape (Region, RegionTmp, 'convexity', 0, 0.98)
            //fill_up_shape (RegionTmp, RegionFillUp, 'area', 0, 100000)

            //消除上下兩條線
            ho_RegionOpening.Dispose();
            HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening, 200,
                1);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
            ho_PanelBoundary.Dispose();
            HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_PanelBoundary, "max_area",
                70);
            //找到Panel長邊的長，做opening濾掉cof邊
            //smallest_rectangle1 (RegionMax, Row1, Column1, Row2, Column2)
            //opening_rectangle1 (RegionMax, PanelBoundary, 1, (Row2-Row1)*0.9)
            //shape_trans (RegionMax, PanelBoundary, 'convex')

            //找到Panel長邊的長，做opening濾掉cof邊剩Sensor區
            hv_Row1.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
            HOperatorSet.SmallestRectangle2(ho_PanelBoundary, out hv_Row1, out hv_Column,
                out hv_Phi, out hv_Length1, out hv_Length2);


            //濾掉 COF 薄膜取得 Panel 矩形
            ho_RegionOpening1.Dispose();
            HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening1, 200, 1);
            ho_RegionSensor.Dispose();
            HOperatorSet.OpeningRectangle1(ho_RegionOpening1, out ho_RegionSensor, 1, 1000);
            //opening_rectangle1 (PanelBoundary, RegionSensor, 1, Length1*2*0.95)
            //Fit Sensor區成四邊形，找到四個角點
            hv_P1.Dispose(); hv_P2.Dispose(); hv_P3.Dispose(); hv_P4.Dispose();
            RE1P(ho_RegionSensor, out hv_P1, out hv_P2, out hv_P3, out hv_P4);



            //RE2P (RegionSensor, P1, P2, P3, P4)
            hv_Row.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               hv_Row = new HTuple();
               hv_Row = hv_Row.TupleConcat(hv_P1.TupleSelect(
                   0));
               hv_Row = hv_Row.TupleConcat(hv_P2.TupleSelect(0));
               hv_Row = hv_Row.TupleConcat(hv_P3.TupleSelect(
                   0));
               hv_Row = hv_Row.TupleConcat(hv_P4.TupleSelect(0));
            }
            hv_Col.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               hv_Col = new HTuple();
               hv_Col = hv_Col.TupleConcat(hv_P1.TupleSelect(
                   1));
               hv_Col = hv_Col.TupleConcat(hv_P2.TupleSelect(1));
               hv_Col = hv_Col.TupleConcat(hv_P3.TupleSelect(
                   1));
               hv_Col = hv_Col.TupleConcat(hv_P4.TupleSelect(1));
            }

            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
               ho_Cross.Dispose();
               HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Row, hv_Col, 40, ( new HTuple(45) ).TupleRad()
                   );
            }
            ho_Region.Dispose();
            ho_RegionFillUp.Dispose();
            ho_RegionOpening.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_RegionOpening1.Dispose();
            ho_RegionSensor.Dispose();
            ho_Cross.Dispose();

            hv_AbsoluteHisto.Dispose();
            hv_RelativeHisto.Dispose();
            hv_MinThresh.Dispose();
            hv_MaxThresh.Dispose();
            hv_Row1.Dispose();
            hv_Column.Dispose();
            hv_Phi.Dispose();
            hv_Length1.Dispose();
            hv_Length2.Dispose();
            hv_P1.Dispose();
            hv_P2.Dispose();
            hv_P3.Dispose();
            hv_P4.Dispose();

            return;
         }
         catch (HalconException HDevExpDefaultException)
         {
            ho_Region.Dispose();
            ho_RegionFillUp.Dispose();
            ho_RegionOpening.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_RegionOpening1.Dispose();
            ho_RegionSensor.Dispose();
            ho_Cross.Dispose();

            hv_AbsoluteHisto.Dispose();
            hv_RelativeHisto.Dispose();
            hv_MinThresh.Dispose();
            hv_MaxThresh.Dispose();
            hv_Row1.Dispose();
            hv_Column.Dispose();
            hv_Phi.Dispose();
            hv_Length1.Dispose();
            hv_Length2.Dispose();
            hv_P1.Dispose();
            hv_P2.Dispose();
            hv_P3.Dispose();
            hv_P4.Dispose();

            throw HDevExpDefaultException;
         }
      }

      public void RE1P(HObject ho_Rectangle, out HTuple hv_P1, out HTuple hv_P2, out HTuple hv_P3,
            out HTuple hv_P4)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Row = new HTuple(), hv_Column = new HTuple();
            // Initialize local and output iconic variables 
            hv_P1 = new HTuple();
            hv_P2 = new HTuple();
            hv_P3 = new HTuple();
            hv_P4 = new HTuple();
            try
            {
                hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_Rectangle, out hv_Row1, out hv_Column1,
                    out hv_Row2, out hv_Column2);
                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenter(ho_Rectangle, out hv_Area, out hv_Row, out hv_Column);
                hv_P1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P1 = new HTuple();
                    hv_P1 = hv_P1.TupleConcat(hv_Row1, hv_Column2);
                }
                hv_P2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P2 = new HTuple();
                    hv_P2 = hv_P2.TupleConcat(hv_Row1, hv_Column1);
                }
                hv_P3.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P3 = new HTuple();
                    hv_P3 = hv_P3.TupleConcat(hv_Row2, hv_Column1);
                }
                hv_P4.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P4 = new HTuple();
                    hv_P4 = hv_P4.TupleConcat(hv_Row2, hv_Column2);
                }

                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void RE2P(HObject ho_Rectangle, out HTuple hv_P1, out HTuple hv_P2, out HTuple hv_P3,
            out HTuple hv_P4)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Phi1 = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_Diagonal = new HTuple();
            HTuple hv_Beta = new HTuple(), hv_Alpha = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_CornerRow = new HTuple();
            HTuple hv_CornerCol = new HTuple();
            // Initialize local and output iconic variables 
            hv_P1 = new HTuple();
            hv_P2 = new HTuple();
            hv_P3 = new HTuple();
            hv_P4 = new HTuple();
            try
            {
                //References for RE2P
                //P2  P1
                //P3  P4
                hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi1.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                HOperatorSet.SmallestRectangle2(ho_Rectangle, out hv_Row, out hv_Column, out hv_Phi1,
                    out hv_Length1, out hv_Length2);
                hv_Diagonal.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Diagonal = (((hv_Length1 * hv_Length1) + (hv_Length2 * hv_Length2))).TupleSqrt()
                        ;
                }
                hv_Beta.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Beta = ((hv_Length2 / hv_Length1)).TupleAtan()
                        ;
                }
                hv_Alpha.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Alpha = hv_Phi1 - hv_Beta;
                }
                hv_Area.Dispose(); hv_Row1.Dispose(); hv_Column1.Dispose();
                HOperatorSet.AreaCenter(ho_Rectangle, out hv_Area, out hv_Row1, out hv_Column1);
                hv_CornerRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_CornerRow = new HTuple();
                    hv_CornerRow = hv_CornerRow.TupleConcat(hv_Row1 - (hv_Diagonal * (hv_Alpha.TupleSin()
                        )));
                    hv_CornerRow = hv_CornerRow.TupleConcat(hv_Row1 - (hv_Diagonal * (((hv_Beta + hv_Phi1)).TupleSin()
                        )));
                    hv_CornerRow = hv_CornerRow.TupleConcat(hv_Row1 + (hv_Diagonal * (hv_Alpha.TupleSin()
                        )));
                    hv_CornerRow = hv_CornerRow.TupleConcat(hv_Row1 + (hv_Diagonal * (((hv_Beta + hv_Phi1)).TupleSin()
                        )));
                }
                hv_CornerCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_CornerCol = new HTuple();
                    hv_CornerCol = hv_CornerCol.TupleConcat(hv_Column1 + (hv_Diagonal * (hv_Alpha.TupleCos()
                        )));
                    hv_CornerCol = hv_CornerCol.TupleConcat(hv_Column1 + (hv_Diagonal * (((hv_Beta + hv_Phi1)).TupleCos()
                        )));
                    hv_CornerCol = hv_CornerCol.TupleConcat(hv_Column1 - (hv_Diagonal * (hv_Alpha.TupleCos()
                        )));
                    hv_CornerCol = hv_CornerCol.TupleConcat(hv_Column1 - (hv_Diagonal * (((hv_Beta + hv_Phi1)).TupleCos()
                        )));
                }
                hv_P1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P1 = new HTuple();
                    hv_P1 = hv_P1.TupleConcat(hv_CornerRow.TupleSelect(
                        0));
                    hv_P1 = hv_P1.TupleConcat(hv_CornerCol.TupleSelect(0));
                }
                hv_P2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P2 = new HTuple();
                    hv_P2 = hv_P2.TupleConcat(hv_CornerRow.TupleSelect(
                        1));
                    hv_P2 = hv_P2.TupleConcat(hv_CornerCol.TupleSelect(1));
                }
                hv_P3.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P3 = new HTuple();
                    hv_P3 = hv_P3.TupleConcat(hv_CornerRow.TupleSelect(
                        2));
                    hv_P3 = hv_P3.TupleConcat(hv_CornerCol.TupleSelect(2));
                }
                hv_P4.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P4 = new HTuple();
                    hv_P4 = hv_P4.TupleConcat(hv_CornerRow.TupleSelect(
                        3));
                    hv_P4 = hv_P4.TupleConcat(hv_CornerCol.TupleSelect(3));
                }

                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi1.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_Diagonal.Dispose();
                hv_Beta.Dispose();
                hv_Alpha.Dispose();
                hv_Area.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_CornerRow.Dispose();
                hv_CornerCol.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi1.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_Diagonal.Dispose();
                hv_Beta.Dispose();
                hv_Alpha.Dispose();
                hv_Area.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_CornerRow.Dispose();
                hv_CornerCol.Dispose();

                throw HDevExpDefaultException;
            }
        }
        #endregion
    }
}
