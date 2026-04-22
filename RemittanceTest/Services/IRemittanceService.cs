/*
修改處 1：CancelRemittance 回傳型別由 tuple 改為 CancelRemittanceResult
修改處 2：新增 CancelRemittanceResult 類別
修改目的：讓 Service 能明確告知 Controller 應回 200 / 400 / 404
*/

namespace RemittanceTest.Services
{
    public interface IRemittanceService
    {
        // 【修改1】原本是 (bool IsSuccess, string Message)
        // 現在改成回傳 CancelRemittanceResult
        // 目的：讓 Controller 能知道要回 200 / 400 / 404
        CancelRemittanceResult CancelRemittance(int id);
    }

    public class CancelRemittanceResult
    {
        public bool IsSuccess { get; set; }

        // 【新增2】加入 StatusCode
        // 目的：讓 Service 把結果分類清楚（200 / 400 / 404）
        public int StatusCode { get; set; }

        // 【新增3】保留訊息給 Controller / 前端顯示
        public string Message { get; set; } = string.Empty;
    }
}