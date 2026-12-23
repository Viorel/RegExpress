import sys
import json
from array import array
import corvus_regex_ecma262

def outputMatch(match):
    print( f'M {match.start()} {match.end()}')
    for g in range(1, regex.groups + 1) :
        print( f'g {match.start(g)} {match.end(g)}' )
    for i, n in enumerate( regex.group_names) :
        print( f'n {i} {match.start(n)} {match.end(n)}' )

try:

    input_json = sys.stdin.read()

    #print( input_json, file = sys.stderr )

    input = json.loads( input_json)

    pattern         = input['pattern']
    text            = input['text']
    flags           = input['flags']
    unicode_version = input['unicode_version']
    timeout         = input['timeout']

    regex = corvus_regex_ecma262.compile( pattern, flags, unicode_version=None if unicode_version=="" else unicode_version, timeout=timeout)

    for i, name in enumerate(regex.group_names):
        print( f'N {i} <{name}>')

    matches = regex.finditer( array("H", text.encode("utf-16-le")))

    for match in matches :
        outputMatch( match)

except:
    exc_type, exc, tb = sys.exc_info()

    print( f"{exc_type.__name__}: {exc}", file = sys.stderr )
