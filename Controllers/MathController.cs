using Microsoft.AspNetCore.Mvc;

namespace Test.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MathController : ControllerBase
    {
        [HttpGet("tinh-lai-kep")]
        public IActionResult TinhLaiKep(double money, double p, int n)
        {
            double tienLai = money * Math.Pow(1 + p / 100, n) - money;
            return Ok(tienLai);
        }

        [HttpPost("solonthu3")]
        public IActionResult SoLonThu3([FromBody] int[] arr)
        {
            if (arr.Length < 3)
            {
                return BadRequest("Mảng phải có ít nhất 3 phần tử.");
            }

            int max = int.MinValue;
            int secondMax = int.MinValue;
            int thirdMax = int.MinValue;

            foreach (int num in arr)
            {
                if (num > max)
                {
                    thirdMax = secondMax;
                    secondMax = max;
                    max = num;
                }
                else if (num > secondMax && num < max)
                {
                    thirdMax = secondMax;
                    secondMax = num;
                }
                else if (num > thirdMax && num < secondMax)
                {
                    thirdMax = num;
                }
            }

            return Ok(thirdMax);

        }
    }
}
