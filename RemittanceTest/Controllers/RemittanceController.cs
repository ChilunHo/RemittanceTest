/*
修改處 1：加入 using RemittanceTest.Services;
修改處 2：加入 _remittanceService 欄位
修改處 3：完成 Constructor Injection
修改處 4：Cancel(int id) 改為呼叫 Service
修改處 5：依回傳結果分流 Ok / NotFound / BadRequest
 */


using Microsoft.AspNetCore.Mvc;
using RemittanceTest.Services;

namespace RemittanceTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RemittanceController : ControllerBase
    {
        // 【修改1】加入 Service 欄位
        private readonly IRemittanceService _remittanceService;

        // 【修改2】完成 Constructor Injection
        // 目的：符合題目要求，透過建構子注入 IRemittanceService
        public RemittanceController(IRemittanceService remittanceService)
        {
            _remittanceService = remittanceService;
        }

        [HttpPost("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            // 【修改3】呼叫 Service，不把商業邏輯寫在 Controller
            var result = _remittanceService.CancelRemittance(id);

            if (result.IsSuccess)
            {
                // 【修改4】成功時回 200
                return Ok(new
                {
                    success = true,
                    message = result.Message
                });
            }

            if (result.StatusCode == 404)
            {
                // 【修改5】找不到資料時回 404
                return NotFound(new
                {
                    success = false,
                    message = result.Message
                });
            }

            // 【修改6】其餘失敗（例如狀態不符）回 400
            return BadRequest(new
            {
                success = false,
                message = result.Message
            });
        }
    }
}