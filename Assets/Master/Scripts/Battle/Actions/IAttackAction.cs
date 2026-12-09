using System.Collections;

namespace RPGTest.Battle.Actions
{
    public interface IAttackAction
    {
        IEnumerator Execute(AttackContext ctx);
    }
}
