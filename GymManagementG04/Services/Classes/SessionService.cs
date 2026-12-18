using AutoMapper;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Classes;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;
using GymManagementG04.ViewModel.Session;

namespace GymManagementG04.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepositorycs sessionRepositorycs;
        private readonly IMapper mapper;
        private readonly ITrainerRepository trainerRepository;

        public SessionService(ISessionRepositorycs sessionRepositorycs,IMapper mapper,ITrainerRepository trainerRepository)
        {
            this.sessionRepositorycs = sessionRepositorycs;
            this.mapper = mapper;
            this.trainerRepository = trainerRepository;
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default)
        {
               var session= await sessionRepositorycs.GetallAsync(ct);


            return mapper.Map<IEnumerable<SessionViewModel>>(session);
        }

        public async Task<bool> GetCreate(CreateSessionViewModel createSessionViewModel, CancellationToken ct = default)
        {
         var cresession=   mapper.Map<Session>(createSessionViewModel);


           return await sessionRepositorycs.AddAsync(cresession)>0;

        }

        public async Task<SessionViewModel> GetDetails(int id, CancellationToken ct = default)
        {
            
              var session= await sessionRepositorycs.FirstOrDefaultAsync(S => S.Id == id, true, ct);

            return  mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropAsync(CancellationToken ct = default)
        {

          var trainers= await  trainerRepository.GetTrainersAsync(ct);

           return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);

        }

        public async Task<UpdateSessionViewModel> UpdateSessions(int id, CancellationToken ct = default)
        {
         var sess= await  sessionRepositorycs.FirstOrDefaultAsync(s=>s.Id == id, true, ct);

           return mapper.Map<UpdateSessionViewModel>(sess);
        }

        public async Task<bool> UpdateSession(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var sess = await sessionRepositorycs.FirstOrDefaultAsync(s=>s.Id==id, true, ct);

             mapper.Map(updateSession, sess);

          return await sessionRepositorycs.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
          var session=await  sessionRepositorycs.FirstOrDefaultAsync(s=>s.Id== id, true, ct);

            return await sessionRepositorycs.DeleteAsync(session, ct) > 0;
        }
    }
}
