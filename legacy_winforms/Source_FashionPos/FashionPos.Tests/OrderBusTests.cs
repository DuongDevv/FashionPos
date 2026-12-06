using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp1.BUS;

namespace FashionPos.Tests
{
    [TestClass]
    public class OrderBusTests
    {
        private OrderBUS _orderBus;

        [TestInitialize]
        public void Setup()
        {
            _orderBus = new OrderBUS();
        }

        [TestMethod]
        public void TotalPayable_WithValidPercentageDiscount_CalculatesCorrectly()
        {
            // Given: Tổng tiền 1,000,000đ và giảm giá 10%
            decimal tongTien = 1000000m;
            string loaiGiamGia = "%";
            decimal giamGia = 10m;

            // When: Tính số tiền khách cần trả
            decimal ketQua = _orderBus.TotalPayable(tongTien, loaiGiamGia, giamGia);

            // Then: Tiền trả phải là 900,000đ
            Assert.AreEqual(900000m, ketQua);
        }

        [TestMethod]
        public void TotalPayable_WithZeroPercentDiscount_ReturnsFullAmount()
        {
            // Given: Giảm giá 0%
            decimal tongTien = 500000m;
            decimal ketQua = _orderBus.TotalPayable(tongTien, "%", 0m);

            // Then: Tiền trả phải giữ nguyên 500,000đ
            Assert.AreEqual(500000m, ketQua);
        }

        [TestMethod]
        public void TotalPayable_With100PercentDiscount_ReturnsZero()
        {
            // Given: Giảm giá 100%
            decimal tongTien = 750000m;
            decimal ketQua = _orderBus.TotalPayable(tongTien, "%", 100m);

            // Then: Tiền trả bằng 0đ
            Assert.AreEqual(0m, ketQua);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void TotalPayable_WithNegativePercentage_ThrowsException()
        {
            // Given: Phần trăm âm (-5%) -> Phải quăng Exception
            _orderBus.TotalPayable(100000m, "%", -5m);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void TotalPayable_WithPercentageExceeding100_ThrowsException()
        {
            // Given: Phần trăm lớn hơn 100% (105%) -> Phải quăng Exception
            _orderBus.TotalPayable(100000m, "%", 105m);
        }

        [TestMethod]
        public void TotalPayable_WithValidFixedAmountDiscount_CalculatesCorrectly()
        {
            // Given: Tổng tiền 500,000đ, giảm tiền mặt 50,000đ
            decimal tongTien = 500000m;
            string loaiGiamGia = "VND";
            decimal giamGia = 50000m;

            // When
            decimal ketQua = _orderBus.TotalPayable(tongTien, loaiGiamGia, giamGia);

            // Then: Tiền trả là 450,000đ
            Assert.AreEqual(450000m, ketQua);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void TotalPayable_WithNegativeFixedAmount_ThrowsException()
        {
            // Given: Số tiền giảm âm -> Phải quăng Exception
            _orderBus.TotalPayable(500000m, "VND", -1000m);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void TotalPayable_WithFixedAmountExceedingSubtotal_ThrowsException()
        {
            // Given: Giảm 600,000đ trên đơn 500,000đ -> Phải quăng Exception
            _orderBus.TotalPayable(500000m, "VND", 600000m);
        }
    }
}
