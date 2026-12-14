using AutoMapper;
using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.Trainer;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;
using System.Linq.Expressions;

namespace GymManagementG04.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper,IMemberShipRepository memberShipRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<bool> DeleteaAsync(int id, CancellationToken ct = default)
        {
           var trainer=await _trainerRepository.FirstOrDefaultAsync(t=>t.Id== id,true,ct);
            if (trainer is null) return false;

         


            return await _trainerRepository.DeleteAsync(trainer, ct)>0;
        }

        public async Task<bool> EditAsync(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct = default)
        {
            if (await _trainerRepository.GetAnyAsync(t => t.Email == createTrainerViewModel.Email)) return false;
            if (await _trainerRepository.GetAnyAsync(t => t.Phone == createTrainerViewModel.Phone)) return false;

            var trainer = _mapper.Map<Trainer>(createTrainerViewModel);

            return await _trainerRepository.AddTrainerAsync(trainer) > 0;


        }

        public async Task<TrainerViewModel?> GetDetalisAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id);

            if (trainer is null) return null;

            var result = _mapper.Map<TrainerViewModel>(trainer);

            return result;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default)
        {
            var result = await _trainerRepository.GetTrainersAsync(ct);


            var trainer = _mapper.Map<IEnumerable<TrainerViewModel>>(result);

            return trainer;


        }

        public async Task<TrainerToUpdateViewModel?> Updateasync(int id, CancellationToken ct = default)
        {
            var result = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            if (result is null) return null;

            var trainerTo = _mapper.Map<TrainerToUpdateViewModel>(result);


            return trainerTo;
        }
        public async Task<bool> Updateasync(int id, TrainerToUpdateViewModel toUpdateViewModel, CancellationToken ct = default)
        {
            var result = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true, ct: ct);

            if (result is null) return false;

            _mapper.Map(toUpdateViewModel, result);

            return await _trainerRepository.saveasync(ct) > 0;




        }
    }
}

        

