#!/bin/bash

source backend/.env

echo "Exporting local database..."

mysqldump -u $LOCAL_USER -p$LOCAL_PASSWORD $LOCAL_DB \
--no-create-info \
--skip-triggers \
--insert-ignore \
| ssh $REMOTE_HOST -p $REMOTE_PORT \
"mysql -u $REMOTE_USER -p$REMOTE_PASSWORD $REMOTE_DB"

echo "Database synced to DEV server."
