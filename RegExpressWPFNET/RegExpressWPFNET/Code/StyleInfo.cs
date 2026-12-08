using System.Collections.Generic;
using System.Linq;
using System.Windows;


namespace RegExpressWPFNET.Code;

public sealed class StyleInfo
{
    readonly List<(DependencyProperty prop, object val)> mValues = [];


    public StyleInfo( string key )
    {
        Init( (Style)App.Current.Resources[key] );
    }

    public StyleInfo( Style style ) => Init( style );

    public IEnumerable<(DependencyProperty prop, object val)> Values => mValues;

    void Init( Style style )
    {
        IEnumerable<Setter> setters = style.Setters.OfType<Setter>( );

        mValues.AddRange( setters.Select( setter => (setter.Property, setter.Value) ) );
    }
}
