using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Repositories
{
    public partial class CrossingsRepository
    {
        private RodsDbContext _db;
        private readonly ILogger<CrossingsRepository> _logger;
        private readonly IMapper _mapper;
        public CrossingsRepository(ILoggerFactory loggerFactory, RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _logger = loggerFactory.CreateLogger<CrossingsRepository>();
            _mapper = mapper;
        }

        public async Task<AwdVm> GetAwdAsync(int occId) => _mapper.Map<AwdVm>(await _db.AWD.FindAsync(occId));
        public async Task<CrossingVm> GetCrossingAsync(int occId) => _mapper.Map<CrossingVm>(await _db.CROSSING.FindAsync(occId));
        public async Task<CrossingVehicleVm> GetCrossingVehicleAsync(int occId) => _mapper.Map<CrossingVehicleVm>(await _db.CROSSING_VEHICLE.FindAsync(occId));
        public async Task<SubdNameVm> GetSubNameByOccIdAsync(int occId) => _mapper.Map<SubdNameVm>(await _db.SUBD_NAME_L.FindAsync(occId));
        public async Task<List<TcLocationVm>> GetTcLocationAsync(string subdNameDescEng) => _mapper.Map<List<TcLocationVm>>(await _db.TC_LOCATION.Where(tl => tl.TC_SUBD_NAME == subdNameDescEng).ToListAsync());
        public async Task<List<TcLocationVm>> GetTcLocationAsync(int subdNameId) => _mapper.Map<List<TcLocationVm>>(await _db.TC_LOCATION.Where(tl => tl.TC_SUBD_NAME_ID == subdNameId).ToListAsync());
        public async Task<int?> GetProductIDByUNNoAsync(string unNo, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly)
        {
            var productType = await GetProductType(filter).Where(un => un.UNNA_NO == unNo).FirstOrDefaultAsync();
            return productType?.PRODUCT_TYPE_ID;
        }

        public async Task<string?> GetUNNoByProductIDAsync(int prodId, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly)
        {
            var product = await GetProductType(filter).Where(p => p.PRODUCT_TYPE_ID == prodId).FirstOrDefaultAsync();
            return product?.UNNA_NO;
        }

        public async Task<bool> UpdateAWDAsync(AwdVm awd)
        {
            bool isSaved = false;
            AWD _awd = await _db.AWD.FindAsync(awd.OccId);
            if (_awd != null)
            {
                _db.Entry(_awd).CurrentValues.SetValues(_mapper.Map<AWD>(awd));
            }
            else
            {
                await _db.AWD.AddAsync(_mapper.Map<AWD>(awd));
            }

            isSaved = await _db.SaveChangesAsync() != 0;
            return isSaved;
        }

        public async Task<bool> UpdateCrossingAsync(CrossingVm crossing)
        {
            bool isSaved = false;

            CROSSING _c = await _db.CROSSING.FindAsync(crossing.OccId);
            if (_c != null)
            {
                _db.Entry(_c).CurrentValues.SetValues(_mapper.Map<CROSSING>(crossing));
            }
            else
            {
                await _db.CROSSING.AddAsync(_mapper.Map<CROSSING>(crossing));
            }

            isSaved = await _db.SaveChangesAsync() != 0;

            return isSaved;
        }

        public async Task<bool> UpdateCrossingVehicleAsync(CrossingVehicleVm vehicle)
        {
            bool isSaved = false;

            CROSSING_VEHICLE _vehicle = await _db.CROSSING_VEHICLE.FindAsync(vehicle.OccId);
            if (_vehicle != null)
            {
                _db.Entry(_vehicle).CurrentValues.SetValues(_mapper.Map<CROSSING_VEHICLE>(vehicle));
            }
            else
            {
                await _db.CROSSING_VEHICLE.AddAsync(_mapper.Map<CROSSING_VEHICLE>(vehicle));
            }

            isSaved = await _db.SaveChangesAsync() != 0;

            return isSaved;
        }

        private IQueryable<PRODUCT_TYPE_L> GetProductType(LookupStatusFilter filter) => filter switch
        {
            LookupStatusFilter.ActiveOnly => _db.PRODUCT_TYPE_L.Where(s => s.STATUS == 0),
            LookupStatusFilter.InactiveOnly => _db.PRODUCT_TYPE_L.Where(s => s.STATUS == 1),
            _ => _db.PRODUCT_TYPE_L
        };
    }
}
