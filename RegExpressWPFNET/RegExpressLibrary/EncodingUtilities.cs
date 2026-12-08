using System;
using System.Collections.Generic;
using System.Text;

namespace RegExpressLibrary;

public static class EncodingUtilities
{
    public static Encoding StrictAsciiEncoding { get; } = Encoding.GetEncoding( Encoding.ASCII.WebName, encoderFallback: EncoderFallback.ExceptionFallback, decoderFallback: DecoderFallback.ExceptionFallback );
}
