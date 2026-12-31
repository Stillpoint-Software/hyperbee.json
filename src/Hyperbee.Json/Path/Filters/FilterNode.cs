using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path.Filters.Values;
using Microsoft.CSharp.RuntimeBinder;

namespace Hyperbee.Json.Path.Filters;

// An evaluator for one part of a filter. FilterBinder<TNode> creates the tree once, and the tree holds no state
// that depends on the item, so that every thread can use it.

internal abstract class FilterNode<TNode>
{
    protected static readonly IValueAccessor<TNode> Accessor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>().ValueAccessor;
    protected static readonly IComparandReader<TNode> Reader = ComparandReader<TNode>.Instance;

    // The value of this part. A test returns a boolean.

    public abstract Comparand<TNode> Evaluate( in TNode current, in TNode root );

    // The outcome when this part is used as a test

    public virtual bool Test( in TNode current, in TNode root )
    {
        var value = Evaluate( current, root );

        return value.Kind switch
        {
            ComparandKind.Boolean => value.Boolean,
            ComparandKind.Integer or ComparandKind.Number => value.Number != 0,
            ComparandKind.String => ComparandComparer<TNode>.GetText( value ).Length > 0,
            ComparandKind.Node => true,
            _ => false
        };
    }

    // The entry point for a whole filter

    public bool IsMatch( in TNode current, in TNode root )
    {
        try
        {
            return Test( current, root );
        }
        catch ( RuntimeBinderException )
        {
            return false; // missing members should act falsy
        }
        catch ( NotSupportedException )
        {
            throw;
        }
        catch ( Exception ex )
        {
            throw new FilterCompilerException( "Error evaluating filter expression.", ex );
        }
    }
}

internal abstract class FilterTestNode<TNode> : FilterNode<TNode>
{
    public abstract override bool Test( in TNode current, in TNode root );

    public sealed override Comparand<TNode> Evaluate( in TNode current, in TNode root ) =>
        Comparand<TNode>.FromBoolean( Test( current, root ) );
}

// A query inside a filter

internal abstract class FilterQueryNode<TNode> : FilterNode<TNode>
{
    public abstract bool IsSingular { get; }
    public abstract IEnumerable<TNode> Select( TNode current, TNode root );
}
