using AutoMapper;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.Trainers;

namespace MVC05.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
           var trainers=await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
         var trainer=await _trainerRepository.FirstOrDefaultAsync(t=>t.Id==id,ct:ct);
            if(trainer==null) return null;
            var viewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);
            viewModel.HasSessions = await _trainerRepository.HasSessionsAsync(id, ct);
            return viewModel;
        }
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            // Email and Phone must be unique
            if (await _trainerRepository.AnyAsync(T => T.Email == createTrainer.Email, ct)) return false;
            if (await _trainerRepository.AnyAsync(T => T.Phone == createTrainer.Phone, ct)) return false;

            var trainer = _mapper.Map<Trainer>(createTrainer);
            // HireDate (CreatedAt) is filled by the DB default GetDate()

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }
        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, ct: ct);
            if (trainer is null) return null;

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            // tracking = true --> EF will notice the changes and SaveChanges will update them
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, true, ct);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(T => T.Email == updateTrainer.Email && T.Id != id, ct)) return false;
            if (await _trainerRepository.AnyAsync(T => T.Phone == updateTrainer.Phone && T.Id != id, ct)) return false;

            _mapper.Map(updateTrainer, trainer);

            return await _trainerRepository.UpdateAsync(trainer,ct) > 0;
        }
        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, true, ct);
            if (trainer is null) return false;

            // Trainers with ANY sessions (past or upcoming) can't be deleted
            if (await _trainerRepository.HasSessionsAsync(id, ct)) return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

     

    
    }
}
