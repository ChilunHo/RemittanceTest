/*
修改處 1：完成 CancelRemittance(int id) 實作
修改處 2：使用 lock (_lockObj) 保護查詢 + 檢核 + 更新流程
修改處 3：加入商業規則
找不到資料 → 404
Status != 0 → 400
Status == 0 → 更新為 9
修改目的：符合題目要求的取消規則，並避免併發問題
 */


using RemittanceTest.Models;

namespace RemittanceTest.Services
{
    public class RemittanceService : IRemittanceService
    {
        // 模擬資料庫 (靜態變數確保跨 Request 資料一致)
        private static readonly List<Remittance> _db = new()
        {
            new Remittance { Id = 1, AccountName = "測試企業A", Amount = 50000, Status = 0 },
            new Remittance { Id = 2, AccountName = "測試企業B", Amount = 12000, Status = 1 }, // 不可取消
            new Remittance { Id = 3, AccountName = "測試企業C", Amount = 30000, Status = 0 }
        };

        private static readonly object _lockObj = new object();
        // 【保留原本提示位置並完成實作】
        // 目的：避免多執行緒 / 多 request 同時修改同一份資料造成 race condition

        public CancelRemittanceResult CancelRemittance(int id)
        {
            // 【修改1】把查詢 + 檢核 + 更新包在 lock 內
            // 目的：確保同一時間只有一個執行緒能操作這段取消流程
            lock (_lockObj) 
            {
                // 【修改2】先找資料
                var remittance = _db.FirstOrDefault(x => x.Id == id);

                if (remittance == null)
                {
                    // 【修改3】找不到資料時回 404
                    return new CancelRemittanceResult
                    {
                        IsSuccess = false,
                        StatusCode = 404,
                        Message = $"找不到 Id = {id} 的匯款資料。"
                    };
                }

                if (remittance.Status != 0)
                {
                    // 【修改4】商業規則檢核
                    // 絕對規則：只有 Status = 0 才能取消，其餘一律 BadRequest
                    return new CancelRemittanceResult
                    {
                        IsSuccess = false,
                        StatusCode = 400,
                        Message = $"目前狀態為 {remittance.Status}，只有狀態 0（待覆核）才可取消。"
                    };
                }

                // 【修改5】通過規則後，才真正改成已取消
                remittance.Status = 9;

                // 【修改6】成功時回 200
                return new CancelRemittanceResult
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "取消成功。"
                };
            }
        }
    }
}