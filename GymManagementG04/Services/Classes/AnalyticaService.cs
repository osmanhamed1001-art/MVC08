using GymManagementG04.Repositorys.Classes;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;
using GymManagementG04.ViewModel.Analytics;

namespace GymManagementG04.Services.Classes
{
    public class AnalyticaService : IAnalyticaService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly ISessionRepositorycs sessionRepositorycs;
        private readonly IplanRepository iplanRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public AnalyticaService(
            IMemberRepository memberRepository, 
            ITrainerRepository trainerRepository ,
            ISessionRepositorycs sessionRepositorycs,
            IplanRepository iplanRepository ,
            IMemberShipRepository memberShipRepository
            )
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.sessionRepositorycs = sessionRepositorycs;
            this.iplanRepository = iplanRepository;
            this.memberShipRepository = memberShipRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticaDataAsync(CancellationToken ct = default)
        {
            var activplans = await iplanRepository.GetAllasnyc(p=>p.IsActive,ct);

            return new AnalyticsViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers=await trainerRepository.CountAsync(null,ct),
                ActiveMembers= await memberRepository.CountAsync(m=>m.Plans.Any(s=>s.StartDate<=DateTime.Now&&s.EndDate>DateTime.Now)),
                UpcomingSessions=await sessionRepositorycs.CountAsync(s=>s.StartDate>DateTime.Now ),
                OngoingSessions =await sessionRepositorycs.CountAsync(S=>S.StartDate<=DateTime.Now && S.EndDate>DateTime.Now),
                CompletedSessions=await sessionRepositorycs .CountAsync(s=>s.StartDate<DateTime.Now),
                ActivePlans = activplans.Count(),



            };


        }
    }
}
