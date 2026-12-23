@echo off
"python-embed-amd64\python.exe" -I -S -X utf8 PythonWorkerCorvusEcma262.py < sampleCorvus1.json
echo -------
"python-embed-amd64\python.exe" -I -S -X utf8 PythonWorkerCorvusEcma262.py < sampleCorvus2.json
echo -------
"python-embed-amd64\python.exe" -I -S -X utf8 PythonWorkerCorvusEcma262.py < sampleCorvus3.json
