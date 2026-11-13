sap.ui.define(function () {
	"use strict";

	return {
		name: "QUnit test suite for the UI5 Application: be.peterkuda.homecentral",
		defaults: {
			page: "ui5://test-resources/be/peterkuda/homecentral/Test.qunit.html?testsuite={suite}&test={name}",
			qunit: {
				version: 2
			},
			sinon: {
				version: 4
			},
			ui5: {
				language: "EN",
				theme: "sap_horizon"
			},
			coverage: {
				only: ["be/peterkuda/homecentral/"],
				never: ["test-resources/be/peterkuda/homecentral/"]
			},
			loader: {
				paths: {
					"be/peterkuda/homecentral": "../"
				}
			}
		},
		tests: {
			"unit/unitTests": {
				title: "Unit tests for be.peterkuda.homecentral"
			},
			"integration/opaTests": {
				title: "Integration tests for be.peterkuda.homecentral"
			}
		}
	};
});
