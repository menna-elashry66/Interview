using Interview.Entities;
using Interview.Repos;

namespace Interview.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _repository;

        public MemberService(IMemberRepo repository)
        {
            _repository = repository;
        }

        public IEnumerable<Member> GetAll()
        {
            return _repository.GetAll();
        }

        public Member GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Member member)
        {
            _repository.Add(member);
            _repository.Save();
        }

        public void Update(Member member)
        {
            _repository.Update(member);
            _repository.Save();
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
            _repository.Save();
        }
    }
}
