using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using APIGroove.Model;
using APIGroove.Service;
using Moq;
using APIGroove.DataBaseContext;

namespace APIGroove
{
    [TestClass]
    public class AuthServiceTests
    {
        private Mock<ApplicationDbContext> _mockContext;
        private Mock<DbSet<User>> _mockUsers;
        private AuthService _authService;
        private List<User> _userList;

        [TestInitialize]
        public void Initialize()
        {
            // Настройка моков для DbContext и DbSet
            _mockContext = new Mock<ApplicationDbContext>();
            _mockUsers = new Mock<DbSet<User>>();
            _userList = new List<User>();

            // Настройка мока DbSet
            _mockUsers.As<IQueryable<User>>().Setup(m => m.Provider).Returns(_userList.AsQueryable().Provider);
            _mockUsers.As<IQueryable<User>>().Setup(m => m.Expression).Returns(_userList.AsQueryable().Expression);
            _mockUsers.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(_userList.AsQueryable().ElementType);
            _mockUsers.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(_userList.AsQueryable().GetEnumerator());

            // Настройка FirstOrDefaultAsync
            _mockUsers.Setup(x => x.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync((Expression<Func<User, bool>> predicate) => _userList.FirstOrDefault(predicate.Compile()));

            // Настройка DbContext для возврата мока DbSet
            _mockContext.Setup(c => c.Users).Returns(_mockUsers.Object);

            // Создание экземпляра сервиса для тестирования
            _authService = new AuthService(_mockContext.Object);
        }
    }
}
