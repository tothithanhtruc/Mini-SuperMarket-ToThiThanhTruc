
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM
        private static readonly List<Customer> _customers = new()
        {
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
        };

        // 1. LẤY DANH SÁCH KHÁCH HÀNG
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. LẤY KHÁCH HÀNG THEO ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }

        // 3. TÌM KIẾM THEO TÊN HOẶC SỐ ĐIỆN THOẠI
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            var result = _customers
                .Where(c =>
                    c.CustomerName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    c.PhoneNumber.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                .ToList();

            return Ok(result);
        }

        // 4. THÊM KHÁCH HÀNG
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (newCustomer == null ||
                string.IsNullOrWhiteSpace(newCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            // Kiểm tra trùng số điện thoại
            if (_customers.Any(c =>
                c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // Tự động tăng ID
            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            _customers.Add(newCustomer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer
            );
        }

        // 5. CẬP NHẬT KHÁCH HÀNG
        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            if (updateCustomer == null ||
                string.IsNullOrWhiteSpace(updateCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            // Kiểm tra trùng số điện thoại với khách hàng khác
            if (_customers.Any(c =>
                c.CustomerId != id &&
                c.PhoneNumber == updateCustomer.PhoneNumber))
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại!"
                });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            return NoContent();
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _customers.Remove(customer);
            return NoContent();
        }
    }
}

   
