LIB_DEST = "wwwroot/lib"

deploy-libraries:
	node tools/deploy-libraries.deploy.js "$(LIB_DEST)"