using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp1.BUS;

namespace FashionPos.Tests
{
    [TestClass]
    public class CustomerBusTests
    {
        private CustomerBUS _customerBus;

        [TestInitialize]
        public void Setup()
        {
            _customerBus = new CustomerBUS();
        }

        [TestMethod]
        public void TinhDiem_ValidAmounts_CalculatesExactPoints()
        {
            // Quy tắc: 1,000đ = 1 điểm
            Assert.AreEqual(250, _customerBus.TinhDiem(250000m));
            Assert.AreEqual(1, _customerBus.TinhDiem(1000m));
            Assert.AreEqual(0, _customerBus.TinhDiem(999m)); // Chưa đủ 1,000đ -> 0 điểm
            Assert.AreEqual(0, _customerBus.TinhDiem(0m));
        }

        [TestMethod]
        public void XepHangThanhVien_BoundaryScores_ReturnsExpectedTier()
        {
            // Mốc 99 điểm (< 100) -> Hạng Đồng
            Assert.AreEqual("Đồng", _customerBus.XepHangThanhVien(99));

            // Mốc 100 điểm (bắt đầu Hạng Bạc) -> Hạng Bạc
            Assert.AreEqual("Bạc", _customerBus.XepHangThanhVien(100));

            // Mốc 199 điểm (< 200) -> Vẫn Hạng Bạc
            Assert.AreEqual("Bạc", _customerBus.XepHangThanhVien(199));

            // Mốc 200 điểm (bắt đầu Hạng Vàng) -> Hạng Vàng
            Assert.AreEqual("Vàng", _customerBus.XepHangThanhVien(200));

            // Mốc 299 điểm (< 300) -> Vẫn Hạng Vàng
            Assert.AreEqual("Vàng", _customerBus.XepHangThanhVien(299));

            // Mốc 300 điểm (bắt đầu Hạng Đen) -> Hạng Đen
            Assert.AreEqual("Đen", _customerBus.XepHangThanhVien(300));

            // Mốc VIP cao (1500 điểm) -> Hạng Đen
            Assert.AreEqual("Đen", _customerBus.XepHangThanhVien(1500));
        }

        [TestMethod]
        public void TinhPhanTramGiam_MembershipTiers_ReturnsExpectedDiscount()
        {
            Assert.AreEqual(0m, _customerBus.TinhPhanTramGiam("Đồng"));
            Assert.AreEqual(0m, _customerBus.TinhPhanTramGiam("Bạc"));
            Assert.AreEqual(5m, _customerBus.TinhPhanTramGiam("Vàng"));
            Assert.AreEqual(10m, _customerBus.TinhPhanTramGiam("Đen"));
            Assert.AreEqual(0m, _customerBus.TinhPhanTramGiam("HạngKhác"));
        }

        [TestMethod]
        public void KiemTraSoDienThoaiHopLe_Valid10And11Digits_ReturnsTrue()
        {
            Assert.IsTrue(_customerBus.KiemTraSoDienThoaiHopLe("0906834761"));
            Assert.IsTrue(_customerBus.KiemTraSoDienThoaiHopLe("0987654321"));
            Assert.IsTrue(_customerBus.KiemTraSoDienThoaiHopLe("01234567890")); // 11 số
        }

        [TestMethod]
        public void KiemTraSoDienThoaiHopLe_InvalidFormat_ReturnsFalse()
        {
            Assert.IsFalse(_customerBus.KiemTraSoDienThoaiHopLe("090683abc")); // Chứa chữ cái
            Assert.IsFalse(_customerBus.KiemTraSoDienThoaiHopLe("090"));       // Quá ngắn (< 10 số)
            Assert.IsFalse(_customerBus.KiemTraSoDienThoaiHopLe("0123456789012")); // Quá dài (> 11 số)
            Assert.IsFalse(_customerBus.KiemTraSoDienThoaiHopLe(""));          // Rỗng
            Assert.IsFalse(_customerBus.KiemTraSoDienThoaiHopLe(null));        // Null
        }
    }
}
