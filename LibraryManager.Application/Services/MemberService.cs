using LibraryManager.Application.Abstractions;
using LibraryManager.Domain.Entities;

namespace LibraryManager.Application.Services
{
    public class MemberService 
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public void AddMember(Member member)
        {
            _memberRepository.Add(member);
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _memberRepository.GetAll();
        }

        public Member GetMemberById(Guid id)
        {
            return _memberRepository.GetById(id);
        }

        public void UpdateMember(Member updatedMember)
        {
            _memberRepository.Update(updatedMember);
        }

        public void RemoveMember(Guid id)
        {
            _memberRepository.Remove(id);
        }
    }
}