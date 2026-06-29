using Badil.Application.Common.Interfaces.Repositories;
using Badil.Domain.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badil.Application.Features.Admin.Queries.GetAdminDashboard
{
    public class GetAdminDashboardQueryHandler
    : IRequestHandler<GetAdminDashboardQuery, AdminDashboardDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IDisputeTicketRepository _disputeTicketRepository;
        private readonly IVerificationRequestRepository _verificationRequestRepository;

        public GetAdminDashboardQueryHandler(
            IUserRepository userRepository,
            IDisputeTicketRepository disputeTicketRepository,
            IVerificationRequestRepository verificationRequestRepository)
        {
            _userRepository = userRepository;
            _disputeTicketRepository = disputeTicketRepository;
            _verificationRequestRepository = verificationRequestRepository;
        }

        public async Task<AdminDashboardDto> Handle(
            GetAdminDashboardQuery request,
            CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllAsync(cancellationToken);
            var disputes = await _disputeTicketRepository.GetAllAsync(cancellationToken);
            var verifications = await _verificationRequestRepository.GetAllAsync(cancellationToken);

            return new AdminDashboardDto
            {
                TotalUsers = users.Count,
                TotalAdmins = users.Count(u => u.Role == UserRole.Admin || u.Role == UserRole.SuperAdmin),
                ActiveDisputes = disputes.Count(d => d.Status == DisputeStatus.open || d.Status == DisputeStatus.UnderInvestigation),
                PendingVerifications = verifications.Count(v => v.Status == VerificationStatus.Pending)
            };
        }
    }
}
