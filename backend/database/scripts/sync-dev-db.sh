#!/bin/bash

source backend/.env

echo "Syncing local database to DEV server..."

mysqldump -u $LOCAL_USER -p $LOCAL_DB \
--no-create-info \
--skip-triggers \
| ssh $REMOTE_HOST \
"mysql -u $REMOTE_USER -p$REMOTE_PASSWORD $REMOTE_DB"

echo "Done."
