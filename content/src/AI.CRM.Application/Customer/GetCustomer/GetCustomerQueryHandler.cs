using AI.CRM.Application.Member.Shared;
using AI.CRM.Application.Exceptions;
using AI.CRM.Application.Shared;
using MassTransit;

namespace AI.CRM.Application.Member.GetMember
{
    public sealed class GetMemberQueryHandler : IConsumer<GetMemberQuery>
    {
        private readonly ICacheService _cacheService;
        private readonly IMemberReadService _MemberReadService;

        public GetMemberQueryHandler(ICacheService cacheService, IMemberReadService MemberReadService)
        {
            _cacheService = cacheService;
            _MemberReadService = MemberReadService;
        }
        /// <summary>
        /// This handler demonstrates the usage of the Cache Aside Pattern.
        /// First, we check if the data is available in the cache (Redis). If not,
        /// we retrieve the data from the database and store it in the cache.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        /// <exception cref="MemberNotFoundApplicationException"></exception>
        public async Task Consume(ConsumeContext<GetMemberQuery> query)
        {
            var cachedMemberDto = await _cacheService.GetAsync<MemberDto>(CacheKeyBuilder.GetMemberKey(query.Message.MemberId), query.CancellationToken);
            if (cachedMemberDto is { })
            {
                await query.RespondAsync(cachedMemberDto);
                return;
            }

            var MemberId = query.Message.MemberId;
            var MemberDto = await _MemberReadService.GetMemberById(MemberId, query.CancellationToken);

            await _cacheService.SetAsync(CacheKeyBuilder.GetMemberKey(MemberId), MemberDto);
            await query.RespondAsync(MemberDto);
        }
    }
}
