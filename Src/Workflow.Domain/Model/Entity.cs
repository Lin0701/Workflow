using MediatR;

namespace Workflow.Domain.Model
{
    public interface IEntity
    {
        IReadOnlyCollection<INotification> DomainEvents { get; }
        void AddDomainEvent(INotification eventItem);
        void RemoveDomainEvent(INotification eventItem);
        void ClearDomainEvents();
    }

    public abstract class Entity<TKey> : IEntity
    {
        int? _requestedHashCode;
        TKey _id = default(TKey)!;
        public TKey Id 
        {
            get
            {
                return _id;
            }
            private set
            {
                _id = value;
            }
        }

        public Entity()
        {         
        }

        public Entity(TKey id)
        {
            this.Id = id;
        }
        public bool IsTransient()
        {
            return this.Id.Equals(default(TKey));
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Entity<TKey>))
                return false;

            if (Object.ReferenceEquals(this, obj))
                return true;

            if (this.GetType() != obj.GetType())
                return false;

            Entity<TKey> item = (Entity<TKey>)obj;

            if (item.IsTransient() || this.IsTransient())
                return false;
            else
                return item.Id.Equals(this.Id);
        }

        public override int GetHashCode()
        {
            if (!_requestedHashCode.HasValue)
                _requestedHashCode = this.Id.GetHashCode() ^ 31; // XOR for random distribution (http://blogs.msdn.com/b/ericlippert/archive/2011/02/28/guidelines-and-rules-for-gethashcode.aspx)

            return _requestedHashCode.Value;
        }
        public static bool operator ==(Entity<TKey> left, Entity<TKey> right)
        {
            if (Object.Equals(left, null))
                return (Object.Equals(right, null)) ? true : false;
            else
                return left.Equals(right);
        }

        public static bool operator !=(Entity<TKey> left, Entity<TKey> right)
        {
            return !(left == right);
        }

        private List<INotification> _domainEvents;
        public IReadOnlyCollection<INotification> DomainEvents => this._domainEvents?.AsReadOnly();

        public void AddDomainEvent(INotification eventItem)
        {
            this._domainEvents = _domainEvents ?? new List<INotification>();
            this._domainEvents.Add(eventItem);
        }

        public void RemoveDomainEvent(INotification eventItem)
        {
            this._domainEvents?.Remove(eventItem);
        }

        public void ClearDomainEvents()
        {
            this._domainEvents?.Clear();
        }
    }
}
