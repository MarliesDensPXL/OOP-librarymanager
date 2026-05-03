using LibraryManager.Domain.Entities;
using LibraryManager.Application.Abstractions;

namespace LibraryManager.Infrastructure.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly List<Member> _members = new List<Member>();

        public MemberRepository()
        {
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            _members.Add(new Member(Guid.NewGuid(), "John", "Doe"));
            _members.Add(new Member(Guid.NewGuid(), "Jane", "Smith"));
            _members.Add(new Member(Guid.NewGuid(), "Alice", "Johnson"));
            _members.Add(new Member(Guid.NewGuid(), "Bob", "Williams"));
            _members.Add(new Member(Guid.NewGuid(), "Carol", "Brown"));
            _members.Add(new Member(Guid.NewGuid(), "David", "Jones"));
            _members.Add(new Member(Guid.NewGuid(), "Emma", "Garcia"));
            _members.Add(new Member(Guid.NewGuid(), "Frank", "Miller"));
            _members.Add(new Member(Guid.NewGuid(), "Grace", "Davis"));
            _members.Add(new Member(Guid.NewGuid(), "Henry", "Rodriguez"));


        }

        public void Add(Member member)
        {
            member.Id = Guid.NewGuid();
            _members.Add(member);
        }

        public IEnumerable<Member> GetAll()
        {
            return _members.ToList();
        }

        public Member GetById(Guid id)
        {
            return _members.FirstOrDefault(m => m.Id == id) ?? throw new KeyNotFoundException();
        }

        public void Remove(Guid id)
        {
            var member = GetById(id);
            if (member != null)
            {
                _members.Remove(member);
            }
        }

        public void Update(Member updatedMember)
        {
            var existingMember = GetById(updatedMember.Id);
            if (existingMember != null)
            {
                existingMember.FirstName = updatedMember.FirstName;
                existingMember.LastName = updatedMember.LastName;
            }
        }
    }
}
