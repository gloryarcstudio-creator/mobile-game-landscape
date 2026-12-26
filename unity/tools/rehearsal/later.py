# later.py SAVE HOURS: the saved game as if it had been left so many hours ago. Every time in it (seconds since 1970) moves by as much as the last one, «seen», has to.
import re, sys, time

text = open(sys.argv[1]).read()
seen = int(re.search(r'"seen":(\d+)', text).group(1))
by = int(time.time() - float(sys.argv[2]) * 3600) - seen
sys.stdout.write(re.sub(r'\b1[789]\d{8}\b', lambda m: str(int(m.group()) + by), text))
