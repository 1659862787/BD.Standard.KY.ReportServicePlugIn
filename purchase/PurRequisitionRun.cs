using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Linq;

namespace BD.Standard.KY.ReportServicePlugIn
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("采购申请单刷新订单日期定时任务")]
    //BD.Standard.KY.ReportServicePlugIn.PurRequisitionRun,BD.Standard.KY.ReportServicePlugInx2
    public class PurRequisitionRun : IScheduleService
    {

        public void Run(Context ctx, Schedule schedule)
        {
            try
            {


                DBUtils.Execute(ctx, "exec KY_ReportUpdateReq");

            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}


/*
--sql
UPDATE r
SET r.FOrCREATEDATE = ISNULL(a.FCREATEDATE, ''),
    r.FOrAPPROVEDATE = ISNULL(a.FAPPROVEDATE, '')
FROM T_PUR_REQENTRY r
INNER JOIN T_PUR_Requisition req 
    ON r.fid = req.fid 
    AND req.FAPPLICATIONDATE > DATEADD(MONTH, -6, GETDATE())
INNER JOIN (
    SELECT 
        FSID,
        -- 聚合 FCREATEDATE，用 ' | ' 分隔，NULL 转为 'NULL'
        STUFF((
            SELECT ' | ' + ISNULL(CONVERT(NVARCHAR(30), FCREATEDATE, 120), 'NULL')
            FROM (
                SELECT DISTINCT FSID, FCREATEDATE, FAPPROVEDATE
                FROM T_PUR_POORDER p
                INNER JOIN T_PUR_POORDERENTRY pe ON p.fid = pe.fid
                INNER JOIN T_PUR_POORDERENTRY_lk pek ON pe.FENTRYID = pek.FENTRYID
                WHERE FSTABLENAME = 'T_PUR_ReqEntry'
            ) AS t2
            WHERE t2.FSID = t1.FSID
            FOR XML PATH('')
        ), 1, 3, '') AS FCREATEDATE,
        -- 聚合 FAPPROVEDATE，同理
        STUFF((
            SELECT ' | ' + ISNULL(CONVERT(NVARCHAR(30), FAPPROVEDATE, 120), 'NULL')
            FROM (
                SELECT DISTINCT FSID, FCREATEDATE, FAPPROVEDATE
                FROM T_PUR_POORDER p
                INNER JOIN T_PUR_POORDERENTRY pe ON p.fid = pe.fid
                INNER JOIN T_PUR_POORDERENTRY_lk pek ON pe.FENTRYID = pek.FENTRYID
                WHERE FSTABLENAME = 'T_PUR_ReqEntry'
            ) AS t2
            WHERE t2.FSID = t1.FSID
            FOR XML PATH('')
        ), 1, 3, '') AS FAPPROVEDATE
    FROM (
        SELECT DISTINCT FSID, FCREATEDATE, FAPPROVEDATE
        FROM T_PUR_POORDER p
        INNER JOIN T_PUR_POORDERENTRY pe ON p.fid = pe.fid
        INNER JOIN T_PUR_POORDERENTRY_lk pek ON pe.FENTRYID = pek.FENTRYID
        WHERE FSTABLENAME = 'T_PUR_ReqEntry'
    ) AS t1
    GROUP BY FSID
) AS a ON r.fentryid = a.FSID*/
