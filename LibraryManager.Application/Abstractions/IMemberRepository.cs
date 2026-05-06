using LibraryManager.Domain.Entities;

namespace LibraryManager.Domain.Abstractions
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAll();
    }
}