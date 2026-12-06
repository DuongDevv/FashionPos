using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp1.BUS;

namespace FashionPos.Tests
{
    [TestClass]
    public class StaffBusTests
    {
        private StaffBUS _staffBus;

        [TestInitialize]
        public void Setup()
        {
            _staffBus = new StaffBUS();
        }

        [TestMethod]
        public void KiemTraMatKhauHopLe_ValidLength_ReturnsTrue()
        {
            Assert.IsTrue(_staffBus.KiemTraMatKhauHopLe("123456"));        // Vừa đủ 6 ký tự
            Assert.IsTrue(_staffBus.KiemTraMatKhauHopLe("AdminPass@2026")); // Mật khẩu mạnh dài
        }

        [TestMethod]
        public void KiemTraMatKhauHopLe_TooShortOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(_staffBus.KiemTraMatKhauHopLe("12345")); // Chỉ 5 ký tự (< 6)
            Assert.IsFalse(_staffBus.KiemTraMatKhauHopLe("1"));     // 1 ký tự
            Assert.IsFalse(_staffBus.KiemTraMatKhauHopLe(""));      // Rỗng
            Assert.IsFalse(_staffBus.KiemTraMatKhauHopLe("   "));   // Toàn khoảng trắng
            Assert.IsFalse(_staffBus.KiemTraMatKhauHopLe(null));   // Null
        }
    }
}
