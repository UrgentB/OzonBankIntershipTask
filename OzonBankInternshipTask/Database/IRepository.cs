using System;

namespace OzonBankInternshipTask.Database;

public interface IRepository<Entity, KeyType, RawData, RawUpdateData>
{
    public void Add(RawData data);
    public Entity GetByKey(KeyType id);
    public void Update(RawUpdateData data);
}
