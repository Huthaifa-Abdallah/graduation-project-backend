using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Abstractions;

namespace Application.User.DeleteUser
{
    public class DeleteUserHandler
    {
        private readonly IUserRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserHandler(IUserRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int id, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) return;

            _repo.Remove(user);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}