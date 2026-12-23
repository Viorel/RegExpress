import sys
import json
import re

def outputMatch(match):
    print( f'M {match.start()} {match.end()}')
    for g in range(1, regex.groups + 1) :
        print( f'g {match.start(g)} {match.end(g)}' )

try:

    input_json = sys.stdin.read()

    #print( input_json, file = sys.stderr )

    input_obj = json.loads(input_json)

    pattern     = input_obj['pattern']
    text        = input_obj['text']
    flags_obj   = input_obj['flags']

    flags = re.NOFLAG
    if flags_obj['ASCII']       : flags |= re.ASCII
    if flags_obj['UNICODE']     : flags |= re.UNICODE # "For compatibility only. Ignored for string patterns (it is the default)"
    if flags_obj['DOTALL']      : flags |= re.DOTALL
    if flags_obj['IGNORECASE']  : flags |= re.IGNORECASE
    if flags_obj['LOCALE']      : flags |= re.LOCALE
    if flags_obj['MULTILINE']   : flags |= re.MULTILINE
    if flags_obj['VERBOSE']     : flags |= re.VERBOSE

    fullmatch = ('fullmatch' in flags_obj) and flags_obj['fullmatch']

    regex = re.compile( pattern, flags)

    #print( f'# {regex_obj.groups}')
    #print( f'# {regex_obj.groupindex}')

    for name, group_index in regex.groupindex.items():
        print( f'N {group_index} <{name}>')

    if fullmatch:
        match = regex.fullmatch( text)

        if match != None:
            outputMatch( match)
    else:
        matches = regex.finditer( text )

        for match in matches :
            outputMatch( match)

except:
    exc_type, exc, tb = sys.exc_info()

    print( f"{exc_type.__name__}: {exc}", file = sys.stderr )
