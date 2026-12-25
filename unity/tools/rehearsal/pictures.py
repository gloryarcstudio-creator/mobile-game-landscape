#!/usr/bin/env python3
"""pictures.py LOG FOLDER: takes the pictures out of the log of a job («PICTURE name», base64, «PICTURE END»)."""
import base64, os, re, sys
name, part, n = None, [], 0
for line in open(sys.argv[1], encoding='utf-8', errors='replace'):
    line = re.sub(r'^\S+Z ', '', line.rstrip('\r\n'))
    if line == 'PICTURE END':
        if name:
            path = os.path.join(sys.argv[2], re.sub(r'[^\w.-]+', '-', name)); os.makedirs(sys.argv[2], exist_ok=True)
            with open(path, 'wb') as f: f.write(base64.b64decode(''.join(part)))
            n += 1
        name, part = None, []
    elif line.startswith('PICTURE '): name, part = line[8:], []
    elif name: part.append(line)
print(n, 'pictures')
