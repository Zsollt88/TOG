namespace TownsOfGyul.Domain.Setup;

// A named yes/no business rule that can be reused and tested on its own.
public interface ISpecification<in T>
{
    bool IsSatisfiedBy(T candidate);
}
