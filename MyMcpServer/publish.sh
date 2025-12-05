#!/bin/bash

# Load environment variables from .env file
if [ -f .env ]; then
    export $(cat .env | grep -v '^#' | xargs)
else
    echo "Error: .env file not found"
    exit 1
fi

# Check if NUGET_API_KEY is set
if [ -z "$NUGET_API_KEY" ]; then
    echo "Error: NUGET_API_KEY is not set in .env file"
    exit 1
fi

# Clean Release folder
echo "Cleaning Release folder..."
rm -rf bin/Release/*

# Build and pack
echo "Building and packing..."
dotnet pack -c Release

if [ $? -ne 0 ]; then
    echo "Error: dotnet pack failed"
    exit 1
fi

# Push to NuGet
echo "Publishing to NuGet..."
dotnet nuget push bin/Release/*.nupkg --api-key $NUGET_API_KEY --source https://api.nuget.org/v3/index.json

if [ $? -eq 0 ]; then
    echo "Successfully published to NuGet!"
else
    echo "Error: Failed to publish to NuGet"
    exit 1
fi
