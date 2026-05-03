using LibraryManager.Domain.Entities;

namespace LibraryManager.Application.Abstractions
{
    public interface IMemberRepository
    {
        void Add(Member member);
        IEnumerable<Member> GetAll();
        Member GetById(Guid id);
        void Remove(Guid id);
        void Update(Member updatedMember);
    }
}