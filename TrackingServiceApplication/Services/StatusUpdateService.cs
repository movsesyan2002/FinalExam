using AutoMapper;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore;
using TrackingServiceCore.Enums;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceInfrastructure.Connection;
using TrackingServiceShared.Dtos.StatusUpdate;

namespace TrackingServiceApplication.Services;

public class StatusUpdateService : IStatusUpdateService
    {
        private readonly AppDbContext _db;
        private readonly IStatusUpdateRepository _statusRepo;
        private readonly IShipmentRepository _shipmentRepo;
        private readonly IMapper _mapper;
        private readonly IMessageQueueService _mq;

        public StatusUpdateService(
            AppDbContext db,
            IStatusUpdateRepository statusRepo,
            IShipmentRepository shipmentRepo,
            IMapper mapper,
            IMessageQueueService mq)
        {
            _db = db;
            _statusRepo = statusRepo;
            _shipmentRepo = shipmentRepo;
            _mapper = mapper;
            _mq = mq;
        }

        // ✅ Get all status updates for a given shipment
        public async Task<StatusUpdateDto> CreateAsync(CreateStatusUpdateDto dto)
        {
            // 1️⃣ Retrieve shipment
            var shipment = await _shipmentRepo.GetByTrackingNumberAsync(dto.TrackingNumber!)
                ?? throw new KeyNotFoundException("Shipment not found");

            // 2️⃣ Parse requested status
            var requestedStatus = Enum.Parse<ShipmentStatus>(dto.Status!, ignoreCase: true);

            // 3️⃣ Validate logical progression
            if (!StatusFlowPolicy.IsValidProgress(shipment.CurrentStatus, requestedStatus))
                throw new InvalidOperationException(
                    $"Invalid status transition {shipment.CurrentStatus} → {requestedStatus}");

            // 4️⃣ Start transaction
            await using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                // 5️⃣ Insert new StatusUpdate record
                var entity = _mapper.Map<StatusUpdate>(dto);
                entity.ShipmentId = shipment.Id;
                entity.Timestamp = DateTimeOffset.UtcNow;

                await _statusRepo.CreateAsync(entity);

                // 6️⃣ Update Shipment’s current status
                shipment.CurrentStatus = requestedStatus;
                await _shipmentRepo.UpdateAsync(shipment);

                // 7️⃣ Save & commit
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                // 8️⃣ Publish to message queue (notify)
                _mq.PublishJson("shipment_status_updates", new
                {
                    ShipmentId = shipment.Id,
                    TrackingNumber = shipment.TrackingNumber,
                    Status = requestedStatus.ToString(),
                    Location = entity.Location,
                    Timestamp = entity.Timestamp
                });

                return _mapper.Map<StatusUpdateDto>(entity);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ✅ Optional: Get updates for shipment
        public async Task<IEnumerable<StatusUpdateDto>> GetByShipmentIdAsync(int shipmentId)
        {
            var updates = await _statusRepo.GetByShipmentIdAsync(shipmentId);
            return _mapper.Map<IEnumerable<StatusUpdateDto>>(updates);
        }

        // ✅ Optional: Get latest update
        public async Task<StatusUpdateDto?> GetLatestForShipmentAsync(int shipmentId)
        {
            var update = await _statusRepo.GetLatestForShipmentAsync(shipmentId);
            return _mapper.Map<StatusUpdateDto?>(update);
        }
    }
    
    